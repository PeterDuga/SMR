using SMR.Application.DTOs;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Interfaces.Services;
using SMR.Domain.Entities;

namespace SMR.Application.Services;

public class ServiceTypeService : IServiceTypeService
{
    private readonly IServiceTypeRepository _serviceTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ServiceTypeService(IServiceTypeRepository serviceTypeRepository, IUnitOfWork unitOfWork)
    {
        _serviceTypeRepository = serviceTypeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ServiceTypeDto>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var serviceTypes = await _serviceTypeRepository.GetAllAsync(activeOnly, cancellationToken);

        return serviceTypes
            .Select(s => new ServiceTypeDto(s.Id, s.Name, s.DurationMinutes, s.IsActive))
            .OrderBy(s => s.Name)
            .ToList();
    }

    public async Task<ServiceTypeDto> CreateAsync(string name, int durationMinutes, CancellationToken cancellationToken = default)
    {
        var serviceType = new ServiceType
        {
            Name = name.Trim(),
            DurationMinutes = durationMinutes,
            IsActive = true
        };

        await _serviceTypeRepository.AddAsync(serviceType, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ServiceTypeDto(serviceType.Id, serviceType.Name, serviceType.DurationMinutes, serviceType.IsActive);
    }
}
