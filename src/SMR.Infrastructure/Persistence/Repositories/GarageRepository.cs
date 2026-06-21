using Microsoft.EntityFrameworkCore;
using SMR.Application.Interfaces.Repositories;
using SMR.Domain.Entities;
using SMR.Infrastructure.Persistence;

namespace SMR.Infrastructure.Persistence.Repositories;

public class GarageRepository : IGarageRepository
{
    private readonly SmrDbContext _context;

    public GarageRepository(SmrDbContext context)
    {
        _context = context;
    }

    public Task<List<Garage>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _context.Garages.AsNoTracking().OrderBy(g => g.Name).ToListAsync(cancellationToken);

    public Task<Garage?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Garages.FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

    public async Task AddAsync(Garage garage, CancellationToken cancellationToken = default) =>
        await _context.Garages.AddAsync(garage, cancellationToken);
}
