using SMR.Application.Common.Exceptions;
using SMR.Application.DTOs;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Interfaces.Services;
using SMR.Domain.Entities;

namespace SMR.Application.Services;

public class MechanicService : IMechanicService
{
    private readonly IMechanicRepository _mechanicRepository;
    private readonly IGarageRepository _garageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MechanicService(IMechanicRepository mechanicRepository, IGarageRepository garageRepository, IUnitOfWork unitOfWork)
    {
        _mechanicRepository = mechanicRepository;
        _garageRepository = garageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<MechanicDto>> GetAllAsync(int? garageId = null, bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var mechanics = await _mechanicRepository.GetAllAsync(garageId, activeOnly, cancellationToken);

        return mechanics
            .Select(ToDto)
            .OrderBy(m => m.GarageName)
            .ThenBy(m => m.Name)
            .ToList();
    }

    public async Task<MechanicDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var mechanic = await _mechanicRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Mechanic), id);

        return ToDto(mechanic);
    }

    public async Task<MechanicDto> CreateAsync(int garageId, string name, CancellationToken cancellationToken = default)
    {
        var garage = await _garageRepository.GetByIdAsync(garageId, cancellationToken)
            ?? throw new NotFoundException(nameof(Garage), garageId);

        var mechanic = new Mechanic
        {
            GarageId = garage.Id,
            Garage = garage,
            Name = name.Trim(),
            IsActive = true
        };

        await _mechanicRepository.AddAsync(mechanic, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(mechanic);
    }

    private static MechanicDto ToDto(Mechanic m) =>
        new(m.Id, m.GarageId, m.Garage?.Name ?? string.Empty, m.Name, m.IsActive);
}
