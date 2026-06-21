using SMR.Domain.Entities;

namespace SMR.Application.Interfaces.Repositories;

public interface ICustomerRepository
{
    /// <summary>
    /// Looks up an existing customer by the exact combination of name, phone and
    /// vehicle registration. Used by the booking flow to decide "re-use vs create".
    /// </summary>
    Task<Customer?> FindExactMatchAsync(string name, string phone, string vehicleRegistration, CancellationToken cancellationToken = default);

    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
}
