using SMR.Application.DTOs;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Interfaces.Services;
using SMR.Domain.Entities;

namespace SMR.Application.Services;

public class GarageService : IGarageService
{
    private readonly IGarageRepository _garageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GarageService(IGarageRepository garageRepository, IUnitOfWork unitOfWork)
    {
        _garageRepository = garageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<GarageDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var garages = await _garageRepository.GetAllAsync(cancellationToken);

        return garages
            .Select(g => new GarageDto(g.Id, g.Name, g.Street, g.Town))
            .OrderBy(g => g.Name)
            .ToList();
    }

    public async Task<GarageDto> CreateAsync(string name, string street, string town, CancellationToken cancellationToken = default)
    {
        var garage = new Garage
        {
            Name = name.Trim(),
            Street = street.Trim(),
            Town = town.Trim()
        };

        await _garageRepository.AddAsync(garage, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new GarageDto(garage.Id, garage.Name, garage.Street, garage.Town);
    }
}
