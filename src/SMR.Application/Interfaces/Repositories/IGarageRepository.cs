using SMR.Domain.Entities;

namespace SMR.Application.Interfaces.Repositories;

public interface IGarageRepository
{
    Task<List<Garage>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Garage?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Garage garage, CancellationToken cancellationToken = default);
}
