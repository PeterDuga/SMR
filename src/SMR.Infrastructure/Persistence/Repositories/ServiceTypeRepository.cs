using Microsoft.EntityFrameworkCore;
using SMR.Application.Interfaces.Repositories;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Repositories;

public class ServiceTypeRepository : IServiceTypeRepository
{
    private readonly SmrDbContext _context;

    public ServiceTypeRepository(SmrDbContext context)
    {
        _context = context;
    }

    public async Task<List<ServiceType>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var query = _context.ServiceTypes.AsNoTracking().AsQueryable();

        if (activeOnly)
        {
            query = query.Where(s => s.IsActive);
        }

        return await query.OrderBy(s => s.Name).ToListAsync(cancellationToken);
    }

    public Task<ServiceType?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.ServiceTypes.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task AddAsync(ServiceType serviceType, CancellationToken cancellationToken = default) =>
        await _context.ServiceTypes.AddAsync(serviceType, cancellationToken);
}
