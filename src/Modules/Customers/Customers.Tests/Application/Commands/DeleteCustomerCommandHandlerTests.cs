using Common.Domain.Exceptions;
using Customers.Application.Commands;
using Customers.Domain.Models;
using Customers.Domain.Repositories;
using Customers.Domain.ValueObjects;
using Customers.InternalShared.Commands;
using Customers.Tests.Builders;
using Customers.Tests.TestHelpers;
using FluentAssertions;
using Moq;
using Xunit;

namespace Customers.Tests.Application.Commands;

public class DeleteCustomerCommandHandlerTests
{
    private readonly Mock<ICustomerRepository> _repositoryMock;
    private readonly DeleteCustomerCommandHandler _handler;

    public DeleteCustomerCommandHandlerTests()
    {
        _repositoryMock = new Mock<ICustomerRepository>();
        _handler = new DeleteCustomerCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldMarkAsDeletedAndSave_WhenCustomerExists()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var existingCustomer = CustomerBuilder.Given().WithId(customerId).Build();
        var command = new DeleteCustomerCommand(customerId);

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(existingCustomer);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.DeleteByIdAsync(customerId, It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowEntityNotFoundException_WhenCustomerNotFound()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new DeleteCustomerCommand(customerId);

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<EntityNotFoundException<Customer>>()
                 .WithMessage($"*{customerId}*");

        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryWithCorrectId_WhenHandlingCommand()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new DeleteCustomerCommand(customerId);

        _repositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Customer?)null);

        // Act & Assert
        try
        {
            await _handler.Handle(command, CancellationToken.None);
        }
        catch (EntityNotFoundException<Customer>)
        {
            // Oczekiwany wyjątek
        }

        _repositoryMock.Verify(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()), Times.Once);
    }
}