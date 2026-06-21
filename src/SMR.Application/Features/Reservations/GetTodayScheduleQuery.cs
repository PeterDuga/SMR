using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Reservations;

/// <summary>Powers the Home Dashboard: today's schedule across all mechanics, optionally filtered to one garage.</summary>
public record GetTodayScheduleQuery(int? GarageId) : IRequest<List<ReservationDto>>;

public class GetTodayScheduleQueryHandler : IRequestHandler<GetTodayScheduleQuery, List<ReservationDto>>
{
    private readonly IReservationService _reservationService;

    public GetTodayScheduleQueryHandler(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    public Task<List<ReservationDto>> Handle(GetTodayScheduleQuery request, CancellationToken cancellationToken) =>
        _reservationService.GetTodayScheduleAsync(request.GarageId, cancellationToken);
}
