using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Reservations;

public record GetReservationsQuery(int? GarageId, DateOnly FromDate, DateOnly ToDate, int? StatusId) : IRequest<List<ReservationDto>>;

public class GetReservationsQueryHandler : IRequestHandler<GetReservationsQuery, List<ReservationDto>>
{
    private readonly IReservationService _reservationService;

    public GetReservationsQueryHandler(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    public Task<List<ReservationDto>> Handle(GetReservationsQuery request, CancellationToken cancellationToken) =>
        _reservationService.GetReservationsAsync(request.GarageId, request.FromDate, request.ToDate, request.StatusId, cancellationToken);
}
