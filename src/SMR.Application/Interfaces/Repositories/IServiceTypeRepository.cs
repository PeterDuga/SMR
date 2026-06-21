using SMR.Domain.Entities;

namespace SMR.Application.Interfaces.Repositories;

public interface IServiceTypeRepository
{
    Task<List<ServiceType>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default);

    Task<ServiceType?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(ServiceType serviceType, CancellationToken cancellationToken = default);
}
