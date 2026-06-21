using SMR.Domain.Entities;

namespace SMR.Application.Interfaces.Repositories;

public interface IMechanicRepository
{
    Task<List<Mechanic>> GetAllAsync(int? garageId = null, bool activeOnly = false, CancellationToken cancellationToken = default);

    Task<Mechanic?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Active mechanics for a garage, ordered by Id - the order in which "first free mechanic" is decided.</summary>
    Task<List<Mechanic>> GetActiveByGarageAsync(int garageId, CancellationToken cancellationToken = default);

    Task AddAsync(Mechanic mechanic, CancellationToken cancellationToken = default);
}
