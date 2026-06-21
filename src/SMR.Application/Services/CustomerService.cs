using SMR.Application.DTOs;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Interfaces.Services;
using SMR.Domain.Entities;

namespace SMR.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerDto> GetOrCreateAsync(string name, string phone, string vehicleRegistration, CancellationToken cancellationToken = default)
    {
        var trimmedName = name.Trim();
        var trimmedPhone = phone.Trim();
        var trimmedReg = vehicleRegistration.Trim().ToUpperInvariant();

        var existing = await _customerRepository.FindExactMatchAsync(trimmedName, trimmedPhone, trimmedReg, cancellationToken);
        if (existing is not null)
        {
            return new CustomerDto(existing.Id, existing.Name, existing.Phone, existing.VehicleRegistration);
        }

        var customer = new Customer
        {
            Name = trimmedName,
            Phone = trimmedPhone,
            VehicleRegistration = trimmedReg
        };

        await _customerRepository.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CustomerDto(customer.Id, customer.Name, customer.Phone, customer.VehicleRegistration);
    }
}
