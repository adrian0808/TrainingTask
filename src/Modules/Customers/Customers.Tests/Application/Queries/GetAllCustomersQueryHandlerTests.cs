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

public class GetAllCustomersQueryHandlerTests
{
    private readonly Mock<ICustomerRepository> _repositoryMock;
    private readonly GetAllCustomersQueryHandler _handler;

    public GetAllCustomersQueryHandlerTests()
    {
        _repositoryMock = new Mock<ICustomerRepository>();
        _handler = new GetAllCustomersQueryHandler(_repositoryMock.Object);
        
        // Konfiguracja Mapster dla testów
        new CustomerMappingConfig().Register(TypeAdapterConfig.GlobalSettings);
    }

    [Fact]
    public async Task Handle_ShouldReturnCustomerDtos_WhenCustomersExist()
    {
        // Arrange
        var customers = new List<Customer>
        {
            CustomerBuilder.Given().WithFirstName("Jan").WithLastName("Kowalski").WithEmail("jan.kowalski@example.com").Build(),
            CustomerBuilder.Given().WithFirstName("Anna").WithLastName("Nowak").WithEmail("anna.nowak@example.com").Build()
        };
        var query = new GetAllCustomersQuery();

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(customers);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        
        var firstCustomer = result.First();
        firstCustomer.FirstName.Should().Be("Jan");
        firstCustomer.LastName.Should().Be("Kowalski");
        firstCustomer.Email.Should().Be("jan.kowalski@example.com");
        
        var secondCustomer = result.Skip(1).First();
        secondCustomer.FirstName.Should().Be("Anna");
        secondCustomer.LastName.Should().Be("Nowak");
        secondCustomer.Email.Should().Be("anna.nowak@example.com");
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoCustomersExist()
    {
        // Arrange
        var query = new GetAllCustomersQuery();

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(new List<Customer>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldCallRepository_WhenHandlingQuery()
    {
        // Arrange
        var query = new GetAllCustomersQuery();

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(new List<Customer>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.GetAllAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}