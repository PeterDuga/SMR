using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.ServiceTypes;

public record GetServiceTypesQuery(bool ActiveOnly = false) : IRequest<List<ServiceTypeDto>>;

public class GetServiceTypesQueryHandler : IRequestHandler<GetServiceTypesQuery, List<ServiceTypeDto>>
{
    private readonly IServiceTypeService _serviceTypeService;

    public GetServiceTypesQueryHandler(IServiceTypeService serviceTypeService)
    {
        _serviceTypeService = serviceTypeService;
    }

    public Task<List<ServiceTypeDto>> Handle(GetServiceTypesQuery request, CancellationToken cancellationToken) =>
        _serviceTypeService.GetAllAsync(request.ActiveOnly, cancellationToken);
}
