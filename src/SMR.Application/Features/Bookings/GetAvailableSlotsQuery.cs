using FluentValidation;
using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Bookings;

/// <summary>Lists bookable slots for the next N days (capped at 7 by default per the requirement), optionally filtered to one garage.</summary>
public record GetAvailableSlotsQuery(int ServiceTypeId, int? GarageId, DateOnly FromDate, DateOnly ToDate) : IRequest<List<SlotDto>>;

public class GetAvailableSlotsQueryHandler : IRequestHandler<GetAvailableSlotsQuery, List<SlotDto>>
{
    private readonly IReservationService _reservationService;

    public GetAvailableSlotsQueryHandler(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    public Task<List<SlotDto>> Handle(GetAvailableSlotsQuery request, CancellationToken cancellationToken) =>
        _reservationService.GetAvailableSlotsAsync(request.GarageId, request.ServiceTypeId, request.FromDate, request.ToDate, cancellationToken);
}

public class GetAvailableSlotsQueryValidator : AbstractValidator<GetAvailableSlotsQuery>
{
    public GetAvailableSlotsQueryValidator()
    {
        RuleFor(x => x.ServiceTypeId).GreaterThan(0);
        RuleFor(x => x.ToDate).GreaterThanOrEqualTo(x => x.FromDate);
        RuleFor(x => x)
            .Must(x => x.ToDate.DayNumber - x.FromDate.DayNumber <= 7)
            .WithMessage("Slots can only be requested up to 7 days ahead.");
    }
}
