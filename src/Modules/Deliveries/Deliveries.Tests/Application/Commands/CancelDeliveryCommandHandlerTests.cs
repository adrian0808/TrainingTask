using Common.Domain.Exceptions;
using Deliveries.Application.Commands;
using Deliveries.Domain.Models;
using Deliveries.Domain.Repositories;
using Deliveries.InternalShared.Commands;
using Deliveries.Tests.Builders;
using FluentAssertions;
using Moq;
using Xunit;

namespace Deliveries.Tests.Application.Commands;

public class CancelDeliveryCommandHandlerTests
{
    private readonly Mock<IDeliveryRepository> _repositoryMock;
    private readonly CancelDeliveryCommandHandler _handler;

    public CancelDeliveryCommandHandlerTests()
    {
        _repositoryMock = new Mock<IDeliveryRepository>();
        _handler = new CancelDeliveryCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCancelDelivery_WhenDeliveryExists()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var delivery = DeliveryBuilder.Given().WithId(deliveryId).Build();
        var command = new CancelDeliveryCommand(deliveryId);

        _repositoryMock.Setup(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(delivery);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        delivery.Status.Should().Be(Deliveries.Domain.DeliveryStatus.Cancelled);
        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowEntityNotFoundException_WhenDeliveryNotFound()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var command = new CancelDeliveryCommand(deliveryId);

        _repositoryMock.Setup(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Delivery?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<EntityNotFoundException<Delivery>>()
            .WithMessage($"*{deliveryId}*");

        _repositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowInvalidFormatException_WhenDeliveryAlreadyCancelled()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var delivery = DeliveryBuilder.Given().WithId(deliveryId).Build();
        delivery.Cancel();
        var command = new CancelDeliveryCommand(deliveryId);

        _repositoryMock.Setup(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(delivery);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<InvalidFormatException>()
            .WithMessage("*Anulowanie możliwe tylko dla dostaw ze statusem Zarejestrowana*");
    }
}
