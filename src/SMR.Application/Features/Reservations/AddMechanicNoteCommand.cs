using FluentValidation;
using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Reservations;

public record AddMechanicNoteCommand(int ReservationId, string Note) : IRequest<ReservationNoteDto>;

public class AddMechanicNoteCommandHandler : IRequestHandler<AddMechanicNoteCommand, ReservationNoteDto>
{
    private readonly IReservationService _reservationService;

    public AddMechanicNoteCommandHandler(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    public Task<ReservationNoteDto> Handle(AddMechanicNoteCommand request, CancellationToken cancellationToken) =>
        _reservationService.AddMechanicNoteAsync(request.ReservationId, request.Note, cancellationToken);
}

public class AddMechanicNoteCommandValidator : AbstractValidator<AddMechanicNoteCommand>
{
    public AddMechanicNoteCommandValidator()
    {
        RuleFor(x => x.ReservationId).GreaterThan(0);
        RuleFor(x => x.Note)
            .NotEmpty().WithMessage("Note text is required.")
            .MaximumLength(4000);
    }
}
