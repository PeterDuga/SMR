using FluentAssertions;
using Moq;
using SMR.Application.Common.Exceptions;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Interfaces.Services;
using SMR.Application.Services;
using SMR.Domain.Entities;
using SMR.Domain.Enums;
using Xunit;

namespace SMR.Application.Tests.Services;

public class ReservationServiceTests
{
    private readonly Mock<IReservationRepository> _reservationRepository = new();
    private readonly Mock<IMechanicRepository> _mechanicRepository = new();
    private readonly Mock<IGarageRepository> _garageRepository = new();
    private readonly Mock<IServiceTypeRepository> _serviceTypeRepository = new();
    private readonly Mock<IRepairStatusRepository> _repairStatusRepository = new();
    private readonly Mock<ICustomerService> _customerService = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ReservationService _sut;

    public ReservationServiceTests()
    {
        _sut = new ReservationService(
            _reservationRepository.Object,
            _mechanicRepository.Object,
            _garageRepository.Object,
            _serviceTypeRepository.Object,
            _repairStatusRepository.Object,
            _customerService.Object,
            _unitOfWork.Object);
    }

    private static ServiceType Inspection() => new() { Id = 1, Name = "Inspection", DurationMinutes = 30, IsActive = true };

    private static Garage DowntownGarage() => new() { Id = 1, Name = "Downtown Garage", Street = "12 Main St", Town = "Springfield" };

    private static Mechanic JohnDoe(int garageId = 1) => new() { Id = 10, Name = "John Doe", GarageId = garageId, IsActive = true };

    // ----------------------------------------------------------------
    // GetAvailableSlotsAsync
    // ----------------------------------------------------------------

    [Fact]
    public async Task GetAvailableSlotsAsync_ThrowsNotFound_WhenServiceTypeDoesNotExist()
    {
        _serviceTypeRepository
            .Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ServiceType?)null);

        var today = DateOnly.FromDateTime(DateTime.Today);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetAvailableSlotsAsync(null, 99, today, today));
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_ThrowsNotFound_WhenGarageDoesNotExist()
    {
        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Inspection());
        _garageRepository.Setup(r => r.GetByIdAsync(404, It.IsAny<CancellationToken>())).ReturnsAsync((Garage?)null);

        var today = DateOnly.FromDateTime(DateTime.Today);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetAvailableSlotsAsync(404, 1, today, today));
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_ReturnsSlotsWithinWorkingHours_WhenMechanicIsFree()
    {
        var serviceType = Inspection();
        var garage = DowntownGarage();
        var mechanic = JohnDoe();

        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(serviceType);
        _garageRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(garage);
        _mechanicRepository.Setup(r => r.GetActiveByGarageAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mechanic> { mechanic });
        _reservationRepository
            .Setup(r => r.GetByMechanicAsync(10, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Reservation>());

        var day = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        var slots = await _sut.GetAvailableSlotsAsync(1, 1, day, day);

        slots.Should().NotBeEmpty();
        slots.Should().OnlyContain(s => s.GarageId == 1);
        slots.First().StartDate.Should().Be(day.ToDateTime(new TimeOnly(8, 0)));
        slots.Should().OnlyContain(s => s.EndDate <= day.ToDateTime(new TimeOnly(17, 0)));
        slots.Should().OnlyContain(s => s.EndDate == s.StartDate.AddMinutes(serviceType.DurationMinutes));
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_ReturnsNoSlots_WhenTheOnlyMechanicIsFullyBookedAllDay()
    {
        var serviceType = Inspection();
        var garage = DowntownGarage();
        var mechanic = JohnDoe();
        var day = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(serviceType);
        _garageRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(garage);
        _mechanicRepository.Setup(r => r.GetActiveByGarageAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mechanic> { mechanic });

        var fullDayBooking = new Reservation
        {
            MechanicId = 10,
            StartDate = day.ToDateTime(new TimeOnly(8, 0)),
            EndDate = day.ToDateTime(new TimeOnly(17, 0))
        };

        _reservationRepository
            .Setup(r => r.GetByMechanicAsync(10, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Reservation> { fullDayBooking });

        var slots = await _sut.GetAvailableSlotsAsync(1, 1, day, day);

        slots.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_SkipsGaragesWithNoActiveMechanics()
    {
        var serviceType = Inspection();
        var garage = DowntownGarage();
        var day = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(serviceType);
        _garageRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(garage);
        _mechanicRepository.Setup(r => r.GetActiveByGarageAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mechanic>());

        var slots = await _sut.GetAvailableSlotsAsync(1, 1, day, day);

        slots.Should().BeEmpty();
        _reservationRepository.Verify(
            r => r.GetByMechanicAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // ----------------------------------------------------------------
    // CreateBookingAsync
    // ----------------------------------------------------------------

    private CreateBookingRequest ValidRequest(DateTime slotStart) =>
        new("Alice Brown", "555-0101", "abc123", 1, 1, slotStart, "Strange noise from the engine.");

    [Fact]
    public async Task CreateBookingAsync_ThrowsNotFound_WhenServiceTypeDoesNotExist()
    {
        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((ServiceType?)null);

        var request = ValidRequest(DateTime.Today.AddDays(1).AddHours(9));

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateBookingAsync(request));
    }

    [Fact]
    public async Task CreateBookingAsync_ThrowsNotFound_WhenGarageDoesNotExist()
    {
        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Inspection());
        _garageRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Garage?)null);

        var request = ValidRequest(DateTime.Today.AddDays(1).AddHours(9));

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateBookingAsync(request));
    }

    [Fact]
    public async Task CreateBookingAsync_ThrowsValidation_WhenSlotIsOutsideWorkingHours()
    {
        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Inspection());
        _garageRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(DowntownGarage());

        // 16:45 + 30 min = 17:15, which is after the 17:00 close.
        var request = ValidRequest(DateTime.Today.AddDays(1).Date.AddHours(16).AddMinutes(45));

        await Assert.ThrowsAsync<ValidationException>(() => _sut.CreateBookingAsync(request));
    }

    [Fact]
    public async Task CreateBookingAsync_ThrowsSlotUnavailable_WhenGarageHasNoActiveMechanics()
    {
        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Inspection());
        _garageRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(DowntownGarage());
        _mechanicRepository.Setup(r => r.GetActiveByGarageAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mechanic>());

        var request = ValidRequest(DateTime.Today.AddDays(1).Date.AddHours(9));

        await Assert.ThrowsAsync<SlotUnavailableException>(() => _sut.CreateBookingAsync(request));
    }

    [Fact]
    public async Task CreateBookingAsync_ThrowsSlotUnavailable_WhenEveryMechanicOverlaps()
    {
        var mechanic = JohnDoe();
        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Inspection());
        _garageRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(DowntownGarage());
        _mechanicRepository.Setup(r => r.GetActiveByGarageAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mechanic> { mechanic });
        _reservationRepository
            .Setup(r => r.HasOverlapAsync(10, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = ValidRequest(DateTime.Today.AddDays(1).Date.AddHours(9));

        await Assert.ThrowsAsync<SlotUnavailableException>(() => _sut.CreateBookingAsync(request));

        _reservationRepository.Verify(r => r.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_AssignsFirstFreeMechanic_ComputesEndDate_AndSaves()
    {
        var serviceType = Inspection();
        var garage = DowntownGarage();
        var busyMechanic = new Mechanic { Id = 9, Name = "Maria Garcia", GarageId = 1, IsActive = true };
        var freeMechanic = new Mechanic { Id = 10, Name = "John Doe", GarageId = 1, IsActive = true };

        _serviceTypeRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(serviceType);
        _garageRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(garage);

        // First in rotation (lower Id) is busy, second is free - service should pick the free one.
        _mechanicRepository
            .Setup(r => r.GetActiveByGarageAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Mechanic> { busyMechanic, freeMechanic });

        _reservationRepository
            .Setup(r => r.HasOverlapAsync(9, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _reservationRepository
            .Setup(r => r.HasOverlapAsync(10, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _customerService
            .Setup(s => s.GetOrCreateAsync("Alice Brown", "555-0101", "abc123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CustomerDto(7, "Alice Brown", "555-0101", "ABC123"));

        Reservation? saved = null;
        _reservationRepository
            .Setup(r => r.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()))
            .Callback<Reservation, CancellationToken>((r, _) =>
            {
                r.Id = 555;
                saved = r;
            })
            .Returns(Task.CompletedTask);

        var slotStart = DateTime.Today.AddDays(1).Date.AddHours(9);
        var request = ValidRequest(slotStart);

        var result = await _sut.CreateBookingAsync(request);

        saved.Should().NotBeNull();
        saved!.MechanicId.Should().Be(10);
        saved.CustomerId.Should().Be(7);
        saved.GarageId.Should().Be(1);
        saved.ServiceTypeId.Should().Be(1);
        saved.StatusId.Should().Be((int)ReservationStatus.Scheduled);
        saved.StartDate.Should().Be(slotStart);
        saved.EndDate.Should().Be(slotStart.AddMinutes(serviceType.DurationMinutes));
        saved.ReferenceNumber.Should().StartWith("SMR-");

        result.ReservationId.Should().Be(555);
        result.MechanicName.Should().Be("John Doe");
        result.GarageName.Should().Be("Downtown Garage");

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // ----------------------------------------------------------------
    // GetByMechanicAsync / GetTodayScheduleAsync / GetReservationsAsync
    // ----------------------------------------------------------------

    [Fact]
    public async Task GetByMechanicAsync_MapsReservations_ToDtos()
    {
        var reservation = BuildFullReservation();

        _reservationRepository
            .Setup(r => r.GetByMechanicAsync(10, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Reservation> { reservation });

        var today = DateOnly.FromDateTime(DateTime.Today);
        var result = await _sut.GetByMechanicAsync(10, today, today.AddDays(1));

        result.Should().ContainSingle();
        result[0].MechanicName.Should().Be("John Doe");
        result[0].CustomerName.Should().Be("Alice Brown");
        result[0].StatusName.Should().Be("Scheduled");
    }

    [Fact]
    public async Task GetTodayScheduleAsync_PassesGarageFilter_ThroughToRepository()
    {
        _reservationRepository
            .Setup(r => r.GetByGarageAsync(1, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Reservation>());

        var result = await _sut.GetTodayScheduleAsync(1);

        result.Should().BeEmpty();
        _reservationRepository.Verify(
            r => r.GetByGarageAsync(1, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetReservationsAsync_FiltersByStatus_WhenStatusIdProvided()
    {
        var scheduled = BuildFullReservation();
        scheduled.StatusId = (int)ReservationStatus.Scheduled;

        var completed = BuildFullReservation();
        completed.StatusId = (int)ReservationStatus.Completed;

        _reservationRepository
            .Setup(r => r.GetByGarageAsync(null, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Reservation> { scheduled, completed });

        var today = DateOnly.FromDateTime(DateTime.Today);
        var result = await _sut.GetReservationsAsync(null, today, today.AddDays(7), (int)ReservationStatus.Completed);

        result.Should().ContainSingle();
        result[0].StatusId.Should().Be((int)ReservationStatus.Completed);
    }

    // ----------------------------------------------------------------
    // GetDetailAsync
    // ----------------------------------------------------------------

    [Fact]
    public async Task GetDetailAsync_ThrowsNotFound_WhenReservationDoesNotExist()
    {
        _reservationRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Reservation?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetDetailAsync(1));
    }

    [Fact]
    public async Task GetDetailAsync_ReturnsNotesInChronologicalOrder()
    {
        var reservation = BuildFullReservation();
        reservation.Notes = new List<ReservationNote>
        {
            new() { Id = 2, Note = "Second note", CreatedAtUtc = new DateTime(2026, 6, 21, 10, 0, 0, DateTimeKind.Utc) },
            new() { Id = 1, Note = "First note", CreatedAtUtc = new DateTime(2026, 6, 21, 9, 0, 0, DateTimeKind.Utc) }
        };

        _reservationRepository.Setup(r => r.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);

        var result = await _sut.GetDetailAsync(reservation.Id);

        result.Notes.Select(n => n.Note).Should().ContainInOrder("First note", "Second note");
    }

    // ----------------------------------------------------------------
    // AddMechanicNoteAsync
    // ----------------------------------------------------------------

    [Fact]
    public async Task AddMechanicNoteAsync_ThrowsValidation_WhenNoteIsEmpty()
    {
        await Assert.ThrowsAsync<ValidationException>(() => _sut.AddMechanicNoteAsync(1, "   "));

        _reservationRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddMechanicNoteAsync_ThrowsNotFound_WhenReservationDoesNotExist()
    {
        _reservationRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Reservation?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.AddMechanicNoteAsync(1, "Looks fine."));
    }

    [Fact]
    public async Task AddMechanicNoteAsync_AppendsNote_AndSaves()
    {
        var reservation = BuildFullReservation();
        _reservationRepository.Setup(r => r.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);

        var result = await _sut.AddMechanicNoteAsync(reservation.Id, "  Replaced the air filter.  ");

        reservation.Notes.Should().ContainSingle(n => n.Note == "Replaced the air filter.");
        result.Note.Should().Be("Replaced the air filter.");
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // ----------------------------------------------------------------
    // UpdateStatusAsync
    // ----------------------------------------------------------------

    [Fact]
    public async Task UpdateStatusAsync_ThrowsNotFound_WhenReservationDoesNotExist()
    {
        _reservationRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Reservation?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateStatusAsync(1, (int)ReservationStatus.InProgress));
    }

    [Fact]
    public async Task UpdateStatusAsync_ThrowsNotFound_WhenStatusDoesNotExist()
    {
        var reservation = BuildFullReservation();
        _reservationRepository.Setup(r => r.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);
        _repairStatusRepository.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((RepairStatus?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateStatusAsync(reservation.Id, 999));
    }

    [Fact]
    public async Task UpdateStatusAsync_ThrowsValidation_WhenTransitionIsNotAllowed()
    {
        var reservation = BuildFullReservation();
        reservation.StatusId = (int)ReservationStatus.Completed;

        _reservationRepository.Setup(r => r.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);
        _repairStatusRepository
            .Setup(r => r.GetByIdAsync((int)ReservationStatus.Scheduled, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RepairStatus { Id = (int)ReservationStatus.Scheduled, Name = "Scheduled" });

        // Completed jobs are terminal - cannot go back to Scheduled.
        await Assert.ThrowsAsync<ValidationException>(() => _sut.UpdateStatusAsync(reservation.Id, (int)ReservationStatus.Scheduled));

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateStatusAsync_UpdatesStatus_AndSaves_WhenTransitionIsAllowed()
    {
        var reservation = BuildFullReservation();
        reservation.StatusId = (int)ReservationStatus.Scheduled;

        _reservationRepository.Setup(r => r.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);
        _repairStatusRepository
            .Setup(r => r.GetByIdAsync((int)ReservationStatus.InProgress, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RepairStatus { Id = (int)ReservationStatus.InProgress, Name = "In Progress" });

        await _sut.UpdateStatusAsync(reservation.Id, (int)ReservationStatus.InProgress);

        reservation.StatusId.Should().Be((int)ReservationStatus.InProgress);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_AllowsSettingTheSameStatusAgain_AsANoOp()
    {
        var reservation = BuildFullReservation();
        reservation.StatusId = (int)ReservationStatus.Scheduled;

        _reservationRepository.Setup(r => r.GetByIdAsync(reservation.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);
        _repairStatusRepository
            .Setup(r => r.GetByIdAsync((int)ReservationStatus.Scheduled, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RepairStatus { Id = (int)ReservationStatus.Scheduled, Name = "Scheduled" });

        await _sut.UpdateStatusAsync(reservation.Id, (int)ReservationStatus.Scheduled);

        reservation.StatusId.Should().Be((int)ReservationStatus.Scheduled);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // ----------------------------------------------------------------
    // Test data helper
    // ----------------------------------------------------------------

    private static Reservation BuildFullReservation()
    {
        var garage = DowntownGarage();
        var mechanic = JohnDoe();
        var serviceType = Inspection();
        var customer = new Customer { Id = 7, Name = "Alice Brown", Phone = "555-0101", VehicleRegistration = "ABC123" };
        var status = new RepairStatus { Id = (int)ReservationStatus.Scheduled, Name = "Scheduled" };

        var start = DateTime.Today.AddDays(1).Date.AddHours(9);

        return new Reservation
        {
            Id = 1,
            CustomerId = customer.Id,
            Customer = customer,
            MechanicId = mechanic.Id,
            Mechanic = mechanic,
            GarageId = garage.Id,
            Garage = garage,
            ServiceTypeId = serviceType.Id,
            ServiceType = serviceType,
            StatusId = status.Id,
            Status = status,
            StartDate = start,
            EndDate = start.AddMinutes(serviceType.DurationMinutes),
            Description = "Strange noise.",
            ReferenceNumber = "SMR-20260622-ABC123",
            CreatedAtUtc = DateTime.UtcNow,
            Notes = new List<ReservationNote>()
        };
    }
}
