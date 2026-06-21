using SMR.Domain.Entities;

namespace SMR.Application.Interfaces.Repositories;

public interface IRepairStatusRepository
{
    Task<List<RepairStatus>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RepairStatus?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
