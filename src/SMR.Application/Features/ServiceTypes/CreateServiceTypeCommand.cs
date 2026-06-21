using FluentValidation;
using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.ServiceTypes;

public record CreateServiceTypeCommand(string Name, int DurationMinutes) : IRequest<ServiceTypeDto>;

public class CreateServiceTypeCommandHandler : IRequestHandler<CreateServiceTypeCommand, ServiceTypeDto>
{
    private readonly IServiceTypeService _serviceTypeService;

    public CreateServiceTypeCommandHandler(IServiceTypeService serviceTypeService)
    {
        _serviceTypeService = serviceTypeService;
    }

    public Task<ServiceTypeDto> Handle(CreateServiceTypeCommand request, CancellationToken cancellationToken) =>
        _serviceTypeService.CreateAsync(request.Name, request.DurationMinutes, cancellationToken);
}

public class CreateServiceTypeCommandValidator : AbstractValidator<CreateServiceTypeCommand>
{
    public CreateServiceTypeCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(5, 480);
    }
}
