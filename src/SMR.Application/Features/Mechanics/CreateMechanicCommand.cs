using FluentValidation;
using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Mechanics;

public record CreateMechanicCommand(int GarageId, string Name) : IRequest<MechanicDto>;

public class CreateMechanicCommandHandler : IRequestHandler<CreateMechanicCommand, MechanicDto>
{
    private readonly IMechanicService _mechanicService;

    public CreateMechanicCommandHandler(IMechanicService mechanicService)
    {
        _mechanicService = mechanicService;
    }

    public Task<MechanicDto> Handle(CreateMechanicCommand request, CancellationToken cancellationToken) =>
        _mechanicService.CreateAsync(request.GarageId, request.Name, cancellationToken);
}

public class CreateMechanicCommandValidator : AbstractValidator<CreateMechanicCommand>
{
    private readonly IGarageRepository _garageRepository;

    public CreateMechanicCommandValidator(IGarageRepository garageRepository)
    {
        _garageRepository = garageRepository;

        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.GarageId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await _garageRepository.GetByIdAsync(id, ct) is not null)
            .WithMessage("The selected garage does not exist.");
    }
}
