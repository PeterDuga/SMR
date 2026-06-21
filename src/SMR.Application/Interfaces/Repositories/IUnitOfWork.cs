namespace SMR.Application.Interfaces.Repositories;

/// <summary>
/// Wraps DbContext.SaveChangesAsync so Application-layer services never
/// reference EF Core (or any persistence technology) directly.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
