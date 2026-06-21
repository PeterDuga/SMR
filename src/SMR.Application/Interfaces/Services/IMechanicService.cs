using SMR.Application.DTOs;

namespace SMR.Application.Interfaces.Services;

public interface IMechanicService
{
    Task<List<MechanicDto>> GetAllAsync(int? garageId = null, bool activeOnly = false, CancellationToken cancellationToken = default);

    Task<MechanicDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<MechanicDto> CreateAsync(int garageId, string name, CancellationToken cancellationToken = default);
}
