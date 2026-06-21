using FluentValidation;
using SMR.Application.Interfaces.Repositories;

namespace SMR.Application.Features.Bookings;

/// <summary>
/// Field-level validation plus an async "is this slot still realistically
/// bookable" check. This is the "application validation" half of the
/// double-booking defence; the database unique constraint on
/// (MechanicId, StartDate) is the second, last-resort half, applied when
/// the handler actually writes the row.
/// </summary>
public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    private readonly IServiceTypeRepository _serviceTypeRepository;
    private readonly IGarageRepository _garageRepository;
    private readonly IMechanicRepository _mechanicRepository;
    private readonly IReservationRepository _reservationRepository;

    public CreateBookingCommandValidator(
        IServiceTypeRepository serviceTypeRepository,
        IGarageRepository garageRepository,
        IMechanicRepository mechanicRepository,
        IReservationRepository reservationRepository)
    {
        _serviceTypeRepository = serviceTypeRepository;
        _garageRepository = garageRepository;
        _mechanicRepository = mechanicRepository;
        _reservationRepository = reservationRepository;

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Customer name is required.")
            .MaximumLength(200);

        RuleFor(x => x.CustomerPhone)
            .NotEmpty().WithMessage("Customer phone number is required.")
            .MaximumLength(30);

        RuleFor(x => x.VehicleRegistration)
            .NotEmpty().WithMessage("Vehicle registration is required.")
            .MaximumLength(20);

        RuleFor(x => x.GarageId)
            .GreaterThan(0)
            .MustAsync(GarageExistsAsync).WithMessage("The selected garage does not exist.");

        RuleFor(x => x.ServiceTypeId)
            .GreaterThan(0)
            .MustAsync(ServiceTypeExistsAsync).WithMessage("The selected service type does not exist.");

        RuleFor(x => x.SlotStart)
            .GreaterThan(DateTime.Now.AddMinutes(-1)).WithMessage("The slot start time must be in the future.");

        RuleFor(x => x.Description)
            .MaximumLength(2000);

        RuleFor(x => x)
            .MustAsync(SlotIsStillAvailableAsync)
            .WithMessage("That slot is no longer available. Please choose another slot.")
            .WithName("SlotStart")
            .When(x => x.GarageId > 0 && x.ServiceTypeId > 0);
    }

    private Task<bool> GarageExistsAsync(int garageId, CancellationToken cancellationToken) =>
        ExistsAsync(() => _garageRepository.GetByIdAsync(garageId, cancellationToken));

    private Task<bool> ServiceTypeExistsAsync(int serviceTypeId, CancellationToken cancellationToken) =>
        ExistsAsync(() => _serviceTypeRepository.GetByIdAsync(serviceTypeId, cancellationToken));

    private static async Task<bool> ExistsAsync<T>(Func<Task<T?>> lookup) where T : class =>
        await lookup() is not null;

    private async Task<bool> SlotIsStillAvailableAsync(CreateBookingCommand command, CancellationToken cancellationToken)
    {
        var serviceType = await _serviceTypeRepository.GetByIdAsync(command.ServiceTypeId, cancellationToken);
        if (serviceType is null)
        {
            // Already reported by the ServiceTypeId rule above.
            return true;
        }

        var activeMechanics = await _mechanicRepository.GetActiveByGarageAsync(command.GarageId, cancellationToken);
        if (activeMechanics.Count == 0)
        {
            return false;
        }

        var slotEnd = command.SlotStart.AddMinutes(serviceType.DurationMinutes);

        foreach (var mechanic in activeMechanics)
        {
            var overlaps = await _reservationRepository.HasOverlapAsync(mechanic.Id, command.SlotStart, slotEnd, cancellationToken);
            if (!overlaps)
            {
                return true;
            }
        }

        return false;
    }
}
