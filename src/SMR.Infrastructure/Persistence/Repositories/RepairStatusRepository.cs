using Microsoft.EntityFrameworkCore;
using SMR.Application.Interfaces.Repositories;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Repositories;

public class RepairStatusRepository : IRepairStatusRepository
{
    private readonly SmrDbContext _context;

    public RepairStatusRepository(SmrDbContext context)
    {
        _context = context;
    }

    public Task<List<RepairStatus>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _context.RepairStatuses.AsNoTracking().OrderBy(s => s.Id).ToListAsync(cancellationToken);

    public Task<RepairStatus?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.RepairStatuses.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
}
