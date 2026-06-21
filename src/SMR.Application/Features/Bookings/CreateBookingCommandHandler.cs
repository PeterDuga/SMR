using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Bookings;

public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingResultDto>
{
    private readonly IReservationService _reservationService;

    public CreateBookingCommandHandler(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    public Task<BookingResultDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var serviceRequest = new CreateBookingRequest(
            request.CustomerName,
            request.CustomerPhone,
            request.VehicleRegistration,
            request.GarageId,
            request.ServiceTypeId,
            request.SlotStart,
            request.Description);

        return _reservationService.CreateBookingAsync(serviceRequest, cancellationToken);
    }
}
