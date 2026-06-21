using FluentAssertions;
using Moq;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Services;
using SMR.Domain.Entities;
using Xunit;

namespace SMR.Application.Tests.Services;

public class ServiceTypeServiceTests
{
    private readonly Mock<IServiceTypeRepository> _serviceTypeRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ServiceTypeService _sut;

    public ServiceTypeServiceTests()
    {
        _sut = new ServiceTypeService(_serviceTypeRepository.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task GetAllAsync_PassesActiveOnlyFlag_ToRepository()
    {
        _serviceTypeRepository
            .Setup(r => r.GetAllAsync(true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ServiceType>
            {
                new() { Id = 1, Name = "Inspection", DurationMinutes = 30, IsActive = true }
            });

        var result = await _sut.GetAllAsync(activeOnly: true);

        result.Should().ContainSingle(s => s.Name == "Inspection" && s.DurationMinutes == 30);
        _serviceTypeRepository.Verify(r => r.GetAllAsync(true, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_AddsServiceType_AndPersists()
    {
        ServiceType? added = null;
        _serviceTypeRepository
            .Setup(r => r.AddAsync(It.IsAny<ServiceType>(), It.IsAny<CancellationToken>()))
            .Callback<ServiceType, CancellationToken>((s, _) =>
            {
                s.Id = 7;
                added = s;
            })
            .Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync("Diagnostics", 45);

        added.Should().NotBeNull();
        added!.IsActive.Should().BeTrue();
        result.Id.Should().Be(7);
        result.Name.Should().Be("Diagnostics");
        result.DurationMinutes.Should().Be(45);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
