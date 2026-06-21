using Microsoft.EntityFrameworkCore;
using SMR.Application.Interfaces.Repositories;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly SmrDbContext _context;

    public ReservationRepository(SmrDbContext context)
    {
        _context = context;
    }

    private IQueryable<Reservation> WithDetails() =>
        _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Mechanic)
            .Include(r => r.Garage)
            .Include(r => r.ServiceType)
            .Include(r => r.Status)
            .Include(r => r.Notes);

    public Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        WithDetails().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<List<Reservation>> GetByMechanicAsync(int mechanicId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default) =>
        WithDetails()
            .AsNoTracking()
            .Where(r => r.MechanicId == mechanicId && r.StartDate >= fromUtc && r.StartDate < toUtc)
            .OrderBy(r => r.StartDate)
            .ToListAsync(cancellationToken);

    public Task<List<Reservation>> GetByGarageAsync(int? garageId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        var query = WithDetails().AsNoTracking()
            .Where(r => r.StartDate >= fromUtc && r.StartDate < toUtc);

        if (garageId.HasValue)
        {
            query = query.Where(r => r.GarageId == garageId.Value);
        }

        return query.OrderBy(r => r.StartDate).ToListAsync(cancellationToken);
    }

    public Task<bool> HasOverlapAsync(int mechanicId, DateTime start, DateTime end, CancellationToken cancellationToken = default) =>
        _context.Reservations
            .AsNoTracking()
            .AnyAsync(r => r.MechanicId == mechanicId && r.StartDate < end && start < r.EndDate, cancellationToken);

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default) =>
        await _context.Reservations.AddAsync(reservation, cancellationToken);
}
