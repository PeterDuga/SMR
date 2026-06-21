using SMR.Application.DTOs;

namespace SMR.Application.Interfaces.Services;

public interface ICustomerService
{
    /// <summary>
    /// Returns the existing customer matching name + phone + vehicle
    /// registration exactly, otherwise creates and returns a new one.
    /// </summary>
    Task<CustomerDto> GetOrCreateAsync(string name, string phone, string vehicleRegistration, CancellationToken cancellationToken = default);
}
