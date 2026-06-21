using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Reservations;

public record GetReservationDetailsQuery(int ReservationId) : IRequest<ReservationDetailDto>;

public class GetReservationDetailsQueryHandler : IRequestHandler<GetReservationDetailsQuery, ReservationDetailDto>
{
    private readonly IReservationService _reservationService;

    public GetReservationDetailsQueryHandler(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    public Task<ReservationDetailDto> Handle(GetReservationDetailsQuery request, CancellationToken cancellationToken) =>
        _reservationService.GetDetailAsync(request.ReservationId, cancellationToken);
}
