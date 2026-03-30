using Customers.Application.Mapping;
using Customers.Application.Queries;
using Customers.Domain.Models;
using Customers.Domain.Repositories;
using Customers.Domain.ValueObjects;
using Customers.InternalShared.Queries;
using Customers.Shared.Dtos;
using Customers.Tests.Builders;
using Customers.Tests.TestHelpers;
using FluentAssertions;
using Mapster;
using Moq;
using Xunit;

namespace Customers.Tests.Application.Queries;

public class GetCustomerByIdQueryHandlerTests
{
    private readonly Mock<ICustomerRepository> _repositoryMock;
    private readonly GetCustomerByIdQueryHandler _handler;

    public GetCustomerByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<ICustomerRepository>();
        _handler = new GetCustomerByIdQueryHandler(_repositoryMock.Object);
        
        // Konfiguracja Mapster dla testów
        new CustomerMappingConfig().Register(TypeAdapterConfig.GlobalSettings);
    }

    [Fact]
    public async Task Handle_ShouldReturnCustomerDto_WhenCustomerExists()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var customer = CustomerBuilder.Given().WithId(customerId).Build();
        var query = new GetCustomerByIdQuery(customerId);

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(customer);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(customerId);
        result.FirstName.Should().Be("Jan");
        result.LastName.Should().Be("Kowalski");
        result!.Pesel.Should().Be(ValidPeselGenerator.GetValidPesel());
        result.PhoneNumber.Should().Be("+48123456789");
        result.Street.Should().Be("ul. Testowa 1");
        result.City.Should().Be("Warszawa");
        result.PostalCode.Should().Be("00-001");
        result.Email.Should().Be("jan.kowalski@example.com");
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenCustomerNotFound()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var query = new GetCustomerByIdQuery(customerId);

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryWithCorrectId_WhenHandlingQuery()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var query = new GetCustomerByIdQuery(customerId);

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()), Times.Once);
    }
}