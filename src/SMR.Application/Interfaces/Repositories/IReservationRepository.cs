using SMR.Domain.Entities;

namespace SMR.Application.Interfaces.Repositories;

public interface IReservationRepository
{
    /// <summary>Returns a fully tracked reservation (with Customer, Mechanic, Garage, ServiceType, Status, Notes) or null.</summary>
    Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>All reservations for one mechanic whose StartDate falls within [fromUtc, toUtc), with related entities loaded.</summary>
    Task<List<Reservation>> GetByMechanicAsync(int mechanicId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);

    /// <summary>All reservations within [fromUtc, toUtc), optionally restricted to one garage, with related entities loaded.</summary>
    Task<List<Reservation>> GetByGarageAsync(int? garageId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);

    /// <summary>True if the given mechanic already has a reservation overlapping [start, end).</summary>
    Task<bool> HasOverlapAsync(int mechanicId, DateTime start, DateTime end, CancellationToken cancellationToken = default);

    Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
}
