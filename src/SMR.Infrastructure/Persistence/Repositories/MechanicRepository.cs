using Microsoft.EntityFrameworkCore;
using SMR.Application.Interfaces.Repositories;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Repositories;

public class MechanicRepository : IMechanicRepository
{
    private readonly SmrDbContext _context;

    public MechanicRepository(SmrDbContext context)
    {
        _context = context;
    }

    public async Task<List<Mechanic>> GetAllAsync(int? garageId = null, bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Mechanics.AsNoTracking().Include(m => m.Garage).AsQueryable();

        if (garageId.HasValue)
        {
            query = query.Where(m => m.GarageId == garageId.Value);
        }

        if (activeOnly)
        {
            query = query.Where(m => m.IsActive);
        }

        return await query.OrderBy(m => m.Name).ToListAsync(cancellationToken);
    }

    public Task<Mechanic?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Mechanics.Include(m => m.Garage).FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public Task<List<Mechanic>> GetActiveByGarageAsync(int garageId, CancellationToken cancellationToken = default) =>
        _context.Mechanics
            .AsNoTracking()
            .Where(m => m.GarageId == garageId && m.IsActive)
            .OrderBy(m => m.Id)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Mechanic mechanic, CancellationToken cancellationToken = default) =>
        await _context.Mechanics.AddAsync(mechanic, cancellationToken);
}
