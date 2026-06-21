using FluentValidation;
using MediatR;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Reservations;

public record UpdateReservationStatusCommand(int ReservationId, int NewStatusId) : IRequest<Unit>;

public class UpdateReservationStatusCommandHandler : IRequestHandler<UpdateReservationStatusCommand, Unit>
{
    private readonly IReservationService _reservationService;

    public UpdateReservationStatusCommandHandler(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    public async Task<Unit> Handle(UpdateReservationStatusCommand request, CancellationToken cancellationToken)
    {
        await _reservationService.UpdateStatusAsync(request.ReservationId, request.NewStatusId, cancellationToken);
        return Unit.Value;
    }
}

public class UpdateReservationStatusCommandValidator : AbstractValidator<UpdateReservationStatusCommand>
{
    public UpdateReservationStatusCommandValidator()
    {
        RuleFor(x => x.ReservationId).GreaterThan(0);
        RuleFor(x => x.NewStatusId).GreaterThan(0);
    }
}
