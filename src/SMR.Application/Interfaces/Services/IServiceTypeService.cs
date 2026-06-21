using SMR.Application.DTOs;

namespace SMR.Application.Interfaces.Services;

public interface IServiceTypeService
{
    Task<List<ServiceTypeDto>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default);

    Task<ServiceTypeDto> CreateAsync(string name, int durationMinutes, CancellationToken cancellationToken = default);
}
