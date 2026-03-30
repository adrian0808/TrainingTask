using Common.Domain.Exceptions;
using Customers.Application.Exceptions;
using Customers.Domain.Models;
using Customers.Application.Commands;
using Customers.Domain.Repositories;
using Customers.Domain.ValueObjects;
using Customers.InternalShared.Commands;
using Customers.Tests.Builders;
using Customers.Tests.TestHelpers;
using FluentAssertions;
using Moq;
using Xunit;

namespace Customers.Tests.Application.Commands;

public class UpdateCustomerCommandHandlerTests
{
    private readonly Mock<ICustomerRepository> _repositoryMock;
    private readonly UpdateCustomerCommandHandler _handler;

    public UpdateCustomerCommandHandlerTests()
    {
        _repositoryMock = new Mock<ICustomerRepository>();
        _handler = new UpdateCustomerCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldUpdateCustomer_WhenValidCommandPassed()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var existingCustomer = CustomerBuilder.Given().WithId(customerId).Build();
        var command = new UpdateCustomerCommand(
            customerId,
            "Piotr",
            "Nowak",
            "+48987654321",
            "ul. Nowa 5",
            "Kraków",
            "30-001",
            "piotr.nowak@example.com"
        );

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(existingCustomer);
        
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        existingCustomer.FirstName.Should().Be("Piotr");
        existingCustomer.LastName.Should().Be("Nowak");
        existingCustomer.PhoneNumber.Value.Should().Be("+48987654321");
        existingCustomer.Email.Value.Should().Be("piotr.nowak@example.com");
        existingCustomer.Address.Street.Should().Be("ul. Nowa 5");
        existingCustomer.Address.City.Should().Be("Kraków");
        existingCustomer.Address.PostalCode.Should().Be("30-001");

        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowEntityNotFoundException_WhenCustomerNotFound()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new UpdateCustomerCommand(
            customerId,
            "Piotr",
            "Nowak",
            "+48987654321",
            "ul. Nowa 5",
            "Kraków",
            "30-001",
            "piotr.nowak@example.com"
        );

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<EntityNotFoundException<Customer>>()
                 .WithMessage($"*{customerId}*");

        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowDuplicateValueException_WhenEmailUsedByAnotherCustomer()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var anotherCustomerId = Guid.NewGuid();
        var existingCustomer = CustomerBuilder.Given().WithId(customerId).Build();
        var anotherCustomer = CustomerBuilder.Given().WithId(anotherCustomerId).WithEmail("piotr.nowak@example.com").Build();
        
        var command = new UpdateCustomerCommand(
            customerId,
            "Piotr",
            "Nowak",
            "+48987654321",
            "ul. Nowa 5",
            "Kraków",
            "30-001",
            "piotr.nowak@example.com"
        );

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(existingCustomer);
        
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(anotherCustomer);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DuplicateValueException>()
                 .WithMessage("Klient o podanym adresie e-mail już istnieje w systemie.")
                 .Where(ex => ex.ParameterName == "Email");

        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldUpdateSuccessfully_WhenSameEmailKeptForSameCustomer()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var existingCustomer = CustomerBuilder.Given().WithId(customerId).Build();
        var command = new UpdateCustomerCommand(
            customerId,
            "Piotr",
            "Nowak",
            "+48987654321",
            "ul. Nowa 5",
            "Kraków",
            "30-001",
            "jan.kowalski@example.com" // Ten sam email co w istniejącym kliencie
        );

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(existingCustomer);
        
        _repositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(existingCustomer); // Ten sam klient

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        existingCustomer.FirstName.Should().Be("Piotr");
        existingCustomer.LastName.Should().Be("Nowak");
        existingCustomer.Email.Value.Should().Be("jan.kowalski@example.com");

        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldNotCheckEmailUniqueness_WhenEmailUnchanged()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var existingCustomer = CustomerBuilder.Given().WithId(customerId).Build();
        var command = new UpdateCustomerCommand(
            customerId,
            "Piotr",
            "Nowak",
            "+48987654321",
            "ul. Nowa 5",
            "Kraków",
            "30-001",
            "jan.kowalski@example.com"
        );

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(existingCustomer);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()), Times.Never);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}