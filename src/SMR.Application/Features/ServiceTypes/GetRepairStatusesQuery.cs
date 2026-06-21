using MediatR;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Repositories;

namespace SMR.Application.Features.ServiceTypes;

public record GetRepairStatusesQuery : IRequest<List<RepairStatusDto>>;

public class GetRepairStatusesQueryHandler : IRequestHandler<GetRepairStatusesQuery, List<RepairStatusDto>>
{
    private readonly IRepairStatusRepository _repairStatusRepository;

    public GetRepairStatusesQueryHandler(IRepairStatusRepository repairStatusRepository)
    {
        _repairStatusRepository = repairStatusRepository;
    }

    public async Task<List<RepairStatusDto>> Handle(GetRepairStatusesQuery request, CancellationToken cancellationToken)
    {
        var statuses = await _repairStatusRepository.GetAllAsync(cancellationToken);
        return statuses.Select(s => new RepairStatusDto(s.Id, s.Name)).ToList();
    }
}
