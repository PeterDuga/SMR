using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Services;

namespace SMR.Application.Features.Mechanics;

public record GetMechanicsQuery(int? GarageId = null, bool ActiveOnly = false) : IRequest<List<MechanicDto>>;

public class GetMechanicsQueryHandler : IRequestHandler<GetMechanicsQuery, List<MechanicDto>>
{
    private readonly IMechanicService _mechanicService;

    public GetMechanicsQueryHandler(IMechanicService mechanicService)
    {
        _mechanicService = mechanicService;
    }

    public Task<List<MechanicDto>> Handle(GetMechanicsQuery request, CancellationToken cancellationToken) =>
        _mechanicService.GetAllAsync(request.GarageId, request.ActiveOnly, cancellationToken);
}
