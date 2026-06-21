using FluentAssertions;
using Moq;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Services;
using SMR.Domain.Entities;
using Xunit;

namespace SMR.Application.Tests.Services;

public class GarageServiceTests
{
    private readonly Mock<IGarageRepository> _garageRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly GarageService _sut;

    public GarageServiceTests()
    {
        _sut = new GarageService(_garageRepository.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsGarages_OrderedByName()
    {
        _garageRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Garage>
            {
                new() { Id = 2, Name = "Riverside Garage", Street = "8 Quay Lane", Town = "Riverton" },
                new() { Id = 1, Name = "Downtown Garage", Street = "12 Main Street", Town = "Springfield" }
            });

        var result = await _sut.GetAllAsync();

        result.Should().HaveCount(2);
        result.Select(g => g.Name).Should().ContainInOrder("Downtown Garage", "Riverside Garage");
    }

    [Fact]
    public async Task CreateAsync_AddsGarage_AndPersistsViaUnitOfWork()
    {
        Garage? added = null;
        _garageRepository
            .Setup(r => r.AddAsync(It.IsAny<Garage>(), It.IsAny<CancellationToken>()))
            .Callback<Garage, CancellationToken>((g, _) =>
            {
                g.Id = 42;
                added = g;
            })
            .Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync("  New Garage  ", " 1 High St ", " Townsville ");

        added.Should().NotBeNull();
        added!.Name.Should().Be("New Garage");
        added.Street.Should().Be("1 High St");
        added.Town.Should().Be("Townsville");

        result.Id.Should().Be(42);
        result.Name.Should().Be("New Garage");

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
