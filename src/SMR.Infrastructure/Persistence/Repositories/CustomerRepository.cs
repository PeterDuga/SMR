using Microsoft.EntityFrameworkCore;
using SMR.Application.Interfaces.Repositories;
using SMR.Domain.Entities;

namespace SMR.Infrastructure.Persistence.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly SmrDbContext _context;

    public CustomerRepository(SmrDbContext context)
    {
        _context = context;
    }

    public Task<Customer?> FindExactMatchAsync(string name, string phone, string vehicleRegistration, CancellationToken cancellationToken = default) =>
        _context.Customers.FirstOrDefaultAsync(
            c => c.Name == name && c.Phone == phone && c.VehicleRegistration == vehicleRegistration,
            cancellationToken);

    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default) =>
        await _context.Customers.AddAsync(customer, cancellationToken);
}
