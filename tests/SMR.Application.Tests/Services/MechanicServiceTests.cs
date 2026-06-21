using FluentAssertions;
using Moq;
using SMR.Application.Common.Exceptions;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Services;
using SMR.Domain.Entities;
using Xunit;

namespace SMR.Application.Tests.Services;

public class MechanicServiceTests
{
    private readonly Mock<IMechanicRepository> _mechanicRepository = new();
    private readonly Mock<IGarageRepository> _garageRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly MechanicService _sut;

    public MechanicServiceTests()
    {
        _sut = new MechanicService(_mechanicRepository.Object, _garageRepository.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMechanics_OrderedByGarageThenName()
    {
        var garage = new Garage { Id = 1, Name = "Downtown Garage" };

        _mechanicRepository
            .Setup(r => r.GetAllAsync(null, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Mechanic>
            {
                new() { Id = 2, Name = "Zara Quinn", GarageId = 1, Garage = garage, IsActive = true },
                new() { Id = 1, Name = "Amir Patel", GarageId = 1, Garage = garage, IsActive = true }
            });

        var result = await _sut.GetAllAsync();

        result.Select(m => m.Name).Should().ContainInOrder("Amir Patel", "Zara Quinn");
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenMechanicDoesNotExist()
    {
        _mechanicRepository
            .Setup(r => r.GetByIdAsync(123, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Mechanic?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(123));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMappedDto_WhenMechanicExists()
    {
        var garage = new Garage { Id = 3, Name = "Northside Garage" };
        _mechanicRepository
            .Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Mechanic { Id = 10, Name = "Tom Becker", GarageId = 3, Garage = garage, IsActive = true });

        var result = await _sut.GetByIdAsync(10);

        result.Id.Should().Be(10);
        result.Name.Should().Be("Tom Becker");
        result.GarageName.Should().Be("Northside Garage");
    }

    [Fact]
    public async Task CreateAsync_ThrowsNotFoundException_WhenGarageDoesNotExist()
    {
        _garageRepository
            .Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Garage?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateAsync(99, "New Mechanic"));

        _mechanicRepository.Verify(r => r.AddAsync(It.IsAny<Mechanic>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_AddsMechanic_AndPersists_WhenGarageExists()
    {
        var garage = new Garage { Id = 1, Name = "Downtown Garage" };
        _garageRepository
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(garage);

        Mechanic? added = null;
        _mechanicRepository
            .Setup(r => r.AddAsync(It.IsAny<Mechanic>(), It.IsAny<CancellationToken>()))
            .Callback<Mechanic, CancellationToken>((m, _) =>
            {
                m.Id = 55;
                added = m;
            })
            .Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync(1, "New Mechanic");

        added.Should().NotBeNull();
        added!.GarageId.Should().Be(1);
        added.IsActive.Should().BeTrue();

        result.Id.Should().Be(55);
        result.GarageName.Should().Be("Downtown Garage");

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
