using FluentAssertions;
using Moq;
using SMR.Application.Interfaces.Repositories;
using SMR.Application.Services;
using SMR.Domain.Entities;
using Xunit;

namespace SMR.Application.Tests.Services;

public class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _customerRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CustomerService _sut;

    public CustomerServiceTests()
    {
        _sut = new CustomerService(_customerRepository.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task GetOrCreateAsync_ReturnsExistingCustomer_WhenExactMatchFound()
    {
        var existing = new Customer { Id = 5, Name = "Alice Brown", Phone = "555-0101", VehicleRegistration = "ABC123" };

        _customerRepository
            .Setup(r => r.FindExactMatchAsync("Alice Brown", "555-0101", "ABC123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var result = await _sut.GetOrCreateAsync("Alice Brown", "555-0101", "ABC123");

        result.Id.Should().Be(5);
        _customerRepository.Verify(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetOrCreateAsync_CreatesNewCustomer_WhenNoExactMatchFound()
    {
        _customerRepository
            .Setup(r => r.FindExactMatchAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        Customer? added = null;
        _customerRepository
            .Setup(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()))
            .Callback<Customer, CancellationToken>((c, _) =>
            {
                c.Id = 99;
                added = c;
            })
            .Returns(Task.CompletedTask);

        var result = await _sut.GetOrCreateAsync(" Bob Wilson ", " 555-0102 ", " def456 ");

        added.Should().NotBeNull();
        added!.Name.Should().Be("Bob Wilson");
        added.Phone.Should().Be("555-0102");
        added.VehicleRegistration.Should().Be("DEF456"); // normalised to upper-case

        result.Id.Should().Be(99);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
