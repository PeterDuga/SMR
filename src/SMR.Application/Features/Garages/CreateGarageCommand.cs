using FluentValidation;
using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Garages;

public record CreateGarageCommand(string Name, string Street, string Town) : IRequest<GarageDto>;

public class CreateGarageCommandHandler : IRequestHandler<CreateGarageCommand, GarageDto>
{
    private readonly IGarageService _garageService;

    public CreateGarageCommandHandler(IGarageService garageService)
    {
        _garageService = garageService;
    }

    public Task<GarageDto> Handle(CreateGarageCommand request, CancellationToken cancellationToken) =>
        _garageService.CreateAsync(request.Name, request.Street, request.Town, cancellationToken);
}

public class CreateGarageCommandValidator : AbstractValidator<CreateGarageCommand>
{
    public CreateGarageCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Street).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Town).NotEmpty().MaximumLength(100);
    }
}
