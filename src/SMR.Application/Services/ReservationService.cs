using SMR.Application.Common.Exceptions;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Interfaces.Services;
using SMR.Domain.Common;
using SMR.Domain.Entities;
using SMR.Domain.Enums;

namespace SMR.Application.Services;

public class ReservationService : IReservationService
{
    /// <summary>Working day window, per the "08:00 to 17:00" requirement.</summary>
    private const int WorkDayStartHour = 8;
    private const int WorkDayEndHour = 17;

    /// <summary>
    /// Step between candidate slot start times when building the public slot
    /// list. Kept small (15 min) so slots line up neatly regardless of which
    /// service type's duration is being searched. This is an MVP
    /// simplification - see README "Design decisions".
    /// </summary>
    private const int SlotGranularityMinutes = 15;

    private readonly IReservationRepository _reservationRepository;
    private readonly IMechanicRepository _mechanicRepository;
    private readonly IGarageRepository _garageRepository;
    private readonly IServiceTypeRepository _serviceTypeRepository;
    private readonly IRepairStatusRepository _repairStatusRepository;
    private readonly ICustomerService _customerService;
    private readonly IUnitOfWork _unitOfWork;

    public ReservationService(
        IReservationRepository reservationRepository,
        IMechanicRepository mechanicRepository,
        IGarageRepository garageRepository,
        IServiceTypeRepository serviceTypeRepository,
        IRepairStatusRepository repairStatusRepository,
        ICustomerService customerService,
        IUnitOfWork unitOfWork)
    {
        _reservationRepository = reservationRepository;
        _mechanicRepository = mechanicRepository;
        _garageRepository = garageRepository;
        _serviceTypeRepository = serviceTypeRepository;
        _repairStatusRepository = repairStatusRepository;
        _customerService = customerService;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<SlotDto>> GetAvailableSlotsAsync(int? garageId, int serviceTypeId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
    {
        var serviceType = await _serviceTypeRepository.GetByIdAsync(serviceTypeId, cancellationToken)
            ?? throw new NotFoundException(nameof(ServiceType), serviceTypeId);

        var garages = garageId.HasValue
            ? new List<Garage> { await _garageRepository.GetByIdAsync(garageId.Value, cancellationToken) ?? throw new NotFoundException(nameof(Garage), garageId.Value) }
            : await _garageRepository.GetAllAsync(cancellationToken);

        var slots = new List<SlotDto>();

        for (var date = fromDate; date <= toDate; date = date.AddDays(1))
        {
            var dayStart = date.ToDateTime(new TimeOnly(WorkDayStartHour, 0));
            var dayEnd = date.ToDateTime(new TimeOnly(WorkDayEndHour, 0));

            foreach (var garage in garages)
            {
                var activeMechanics = await _mechanicRepository.GetActiveByGarageAsync(garage.Id, cancellationToken);
                if (activeMechanics.Count == 0)
                {
                    continue;
                }

                var busyByMechanic = new Dictionary<int, List<(DateTime Start, DateTime End)>>();
                foreach (var mechanic in activeMechanics)
                {
                    var existing = await _reservationRepository.GetByMechanicAsync(mechanic.Id, dayStart, dayEnd, cancellationToken);
                    busyByMechanic[mechanic.Id] = existing.Select(r => (r.StartDate, r.EndDate)).ToList();
                }

                for (var slotStart = dayStart;
                     slotStart.AddMinutes(serviceType.DurationMinutes) <= dayEnd;
                     slotStart = slotStart.AddMinutes(SlotGranularityMinutes))
                {
                    var slotEnd = slotStart.AddMinutes(serviceType.DurationMinutes);

                    var anyMechanicFree = activeMechanics.Any(m =>
                        !busyByMechanic[m.Id].Any(b => Overlaps(b.Start, b.End, slotStart, slotEnd)));

                    if (anyMechanicFree)
                    {
                        slots.Add(new SlotDto(garage.Id, garage.Name, serviceType.Id, slotStart, slotEnd));
                    }
                }
            }
        }

        return slots
            .OrderBy(s => s.StartDate)
            .ThenBy(s => s.GarageName)
            .ToList();
    }

    public async Task<BookingResultDto> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default)
    {
        var serviceType = await _serviceTypeRepository.GetByIdAsync(request.ServiceTypeId, cancellationToken)
            ?? throw new NotFoundException(nameof(ServiceType), request.ServiceTypeId);

        var garage = await _garageRepository.GetByIdAsync(request.GarageId, cancellationToken)
            ?? throw new NotFoundException(nameof(Garage), request.GarageId);

        var slotStart = request.SlotStart;
        var slotEnd = slotStart.AddMinutes(serviceType.DurationMinutes);

        EnsureWithinWorkingHours(slotStart, slotEnd);

        var activeMechanics = await _mechanicRepository.GetActiveByGarageAsync(garage.Id, cancellationToken);
        if (activeMechanics.Count == 0)
        {
            throw new SlotUnavailableException("No mechanics are configured for this garage.");
        }

        Mechanic? assignedMechanic = null;
        foreach (var mechanic in activeMechanics.OrderBy(m => m.Id))
        {
            var overlaps = await _reservationRepository.HasOverlapAsync(mechanic.Id, slotStart, slotEnd, cancellationToken);
            if (!overlaps)
            {
                assignedMechanic = mechanic;
                break;
            }
        }

        if (assignedMechanic is null)
        {
            throw new SlotUnavailableException();
        }

        var customer = await _customerService.GetOrCreateAsync(
            request.CustomerName, request.CustomerPhone, request.VehicleRegistration, cancellationToken);

        var reservation = new Reservation
        {
            CustomerId = customer.Id,
            MechanicId = assignedMechanic.Id,
            ServiceTypeId = serviceType.Id,
            GarageId = garage.Id,
            StatusId = (int)ReservationStatus.Scheduled,
            StartDate = slotStart,
            EndDate = slotEnd,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            ReferenceNumber = ReservationReferenceGenerator.Generate(slotStart),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _reservationRepository.AddAsync(reservation, cancellationToken);

        // The DB-level unique constraint on (MechanicId, StartDate) is the
        // last line of defence against a race between two concurrent
        // bookings that both pass the in-memory overlap check above. The
        // Infrastructure UnitOfWork translates that constraint violation
        // into a SlotUnavailableException, which the caller (the booking
        // page) catches to ask the customer to pick another slot.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new BookingResultDto(reservation.Id, reservation.ReferenceNumber, assignedMechanic.Name, garage.Name, reservation.StartDate, reservation.EndDate);
    }

    public async Task<List<ReservationDto>> GetByMechanicAsync(int mechanicId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
    {
        var from = fromDate.ToDateTime(TimeOnly.MinValue);
        var toExclusive = toDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var reservations = await _reservationRepository.GetByMechanicAsync(mechanicId, from, toExclusive, cancellationToken);

        return reservations.OrderBy(r => r.StartDate).Select(ToDto).ToList();
    }

    public async Task<List<ReservationDto>> GetTodayScheduleAsync(int? garageId, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var from = today.ToDateTime(TimeOnly.MinValue);
        var to = today.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var reservations = await _reservationRepository.GetByGarageAsync(garageId, from, to, cancellationToken);

        return reservations.OrderBy(r => r.StartDate).Select(ToDto).ToList();
    }

    public async Task<List<ReservationDto>> GetReservationsAsync(int? garageId, DateOnly fromDate, DateOnly toDate, int? statusId, CancellationToken cancellationToken = default)
    {
        var from = fromDate.ToDateTime(TimeOnly.MinValue);
        var toExclusive = toDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var reservations = await _reservationRepository.GetByGarageAsync(garageId, from, toExclusive, cancellationToken);

        if (statusId.HasValue)
        {
            reservations = reservations.Where(r => r.StatusId == statusId.Value).ToList();
        }

        return reservations.OrderBy(r => r.StartDate).Select(ToDto).ToList();
    }

    public async Task<ReservationDetailDto> GetDetailAsync(int reservationId, CancellationToken cancellationToken = default)
    {
        var reservation = await _reservationRepository.GetByIdAsync(reservationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Reservation), reservationId);

        return ToDetailDto(reservation);
    }

    public async Task<ReservationNoteDto> AddMechanicNoteAsync(int reservationId, string note, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(note))
        {
            throw new Common.Exceptions.ValidationException("Note text is required.");
        }

        var reservation = await _reservationRepository.GetByIdAsync(reservationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Reservation), reservationId);

        var entry = new ReservationNote
        {
            ReservationId = reservation.Id,
            Note = note.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        reservation.Notes.Add(entry);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ReservationNoteDto(entry.Id, entry.Note, entry.CreatedAtUtc);
    }

    public async Task UpdateStatusAsync(int reservationId, int newStatusId, CancellationToken cancellationToken = default)
    {
        var reservation = await _reservationRepository.GetByIdAsync(reservationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Reservation), reservationId);

        var status = await _repairStatusRepository.GetByIdAsync(newStatusId, cancellationToken)
            ?? throw new NotFoundException(nameof(RepairStatus), newStatusId);

        var currentStatus = (ReservationStatus)reservation.StatusId;
        var targetStatus = (ReservationStatus)status.Id;

        if (!ReservationStatusTransitions.CanTransition(currentStatus, targetStatus))
        {
            throw new Common.Exceptions.ValidationException(
                $"Cannot move a reservation from \"{currentStatus}\" to \"{targetStatus}\".");
        }

        reservation.StatusId = status.Id;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void EnsureWithinWorkingHours(DateTime slotStart, DateTime slotEnd)
    {
        var startOfDay = TimeSpan.FromHours(WorkDayStartHour);
        var endOfDay = TimeSpan.FromHours(WorkDayEndHour);

        if (slotEnd.Date != slotStart.Date || slotStart.TimeOfDay < startOfDay || slotEnd.TimeOfDay > endOfDay)
        {
            throw new Common.Exceptions.ValidationException(
                $"Appointments must fit within the working day ({WorkDayStartHour:00}:00-{WorkDayEndHour:00}:00).");
        }
    }

    private static bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd) =>
        aStart < bEnd && bStart < aEnd;

    private static ReservationDto ToDto(Reservation r) => new(
        r.Id,
        r.ReferenceNumber,
        r.StartDate,
        r.EndDate,
        r.StatusId,
        r.Status?.Name ?? string.Empty,
        r.MechanicId,
        r.Mechanic?.Name ?? string.Empty,
        r.GarageId,
        r.Garage?.Name ?? string.Empty,
        r.ServiceTypeId,
        r.ServiceType?.Name ?? string.Empty,
        r.CustomerId,
        r.Customer?.Name ?? string.Empty,
        r.Customer?.Phone ?? string.Empty,
        r.Customer?.VehicleRegistration ?? string.Empty);

    private static ReservationDetailDto ToDetailDto(Reservation r) => new(
        r.Id,
        r.ReferenceNumber,
        r.StartDate,
        r.EndDate,
        r.StatusId,
        r.Status?.Name ?? string.Empty,
        r.Description,
        r.MechanicId,
        r.Mechanic?.Name ?? string.Empty,
        r.GarageId,
        r.Garage?.Name ?? string.Empty,
        r.ServiceTypeId,
        r.ServiceType?.Name ?? string.Empty,
        r.ServiceType?.DurationMinutes ?? 0,
        new CustomerDto(r.CustomerId, r.Customer?.Name ?? string.Empty, r.Customer?.Phone ?? string.Empty, r.Customer?.VehicleRegistration ?? string.Empty),
        r.Notes.OrderBy(n => n.CreatedAtUtc).Select(n => new ReservationNoteDto(n.Id, n.Note, n.CreatedAtUtc)).ToList());
}
