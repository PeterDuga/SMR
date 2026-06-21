using SMR.Application.DTOs;

namespace SMR.Application.Interfaces.Services;

public interface IGarageService
{
    Task<List<GarageDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<GarageDto> CreateAsync(string name, string street, string town, CancellationToken cancellationToken = default);
}
