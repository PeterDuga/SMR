using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Reservations;

/// <summary>Appointments assigned to one mechanic for today and tomorrow (or any other date range).</summary>
public record GetMechanicAppointmentsQuery(int MechanicId, DateOnly FromDate, DateOnly ToDate) : IRequest<List<ReservationDto>>;

public class GetMechanicAppointmentsQueryHandler : IRequestHandler<GetMechanicAppointmentsQuery, List<ReservationDto>>
{
    private readonly IReservationService _reservationService;

    public GetMechanicAppointmentsQueryHandler(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    public Task<List<ReservationDto>> Handle(GetMechanicAppointmentsQuery request, CancellationToken cancellationToken) =>
        _reservationService.GetByMechanicAsync(request.MechanicId, request.FromDate, request.ToDate, cancellationToken);
}
