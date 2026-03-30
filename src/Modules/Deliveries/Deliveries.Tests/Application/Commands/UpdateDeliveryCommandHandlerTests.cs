using Common.Domain.Exceptions;
using Deliveries.Application.Commands;
using Deliveries.Domain.Models;
using Deliveries.Domain.Repositories;
using Deliveries.InternalShared.Commands;
using Deliveries.Shared.Dtos;
using Deliveries.Tests.Builders;
using FluentAssertions;
using Materials.Domain.Models;
using Materials.Tests.Builders;
using Moq;
using Xunit;

namespace Deliveries.Tests.Application.Commands;

public class UpdateDeliveryCommandHandlerTests
{
    private readonly Mock<IDeliveryRepository> _deliveryRepositoryMock;
    private readonly Mock<Materials.Domain.Repositories.IMaterialRepository> _materialRepositoryMock;
    private readonly UpdateDeliveryCommandHandler _handler;

    public UpdateDeliveryCommandHandlerTests()
    {
        _deliveryRepositoryMock = new Mock<IDeliveryRepository>();
        _materialRepositoryMock = new Mock<Materials.Domain.Repositories.IMaterialRepository>();
        _handler = new UpdateDeliveryCommandHandler(
            _deliveryRepositoryMock.Object,
            _materialRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldUpdateDelivery_WhenValidCommandPassed()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var materialId = Guid.NewGuid();
        var delivery = DeliveryBuilder.Given().WithId(deliveryId).WithSingleItem(materialId, 10m).Build();
        var material = MaterialBuilder.Given().WithId(materialId).Build();
        var newDate = DateTime.UtcNow.AddDays(2).Date;

        var command = new UpdateDeliveryCommand(
            deliveryId,
            newDate,
            new[] { new DeliveryItemDto(materialId, 25m) });

        _deliveryRepositoryMock.Setup(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(delivery);
        _materialRepositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(material);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        delivery.DeliveryDate.Should().Be(newDate);
        delivery.Items.First().Quantity.Should().Be(25m);
        _deliveryRepositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowEntityNotFoundException_WhenDeliveryNotFound()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var command = new UpdateDeliveryCommand(deliveryId, DateTime.UtcNow, new[] { new DeliveryItemDto(Guid.NewGuid(), 10m) });

        _deliveryRepositoryMock.Setup(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Delivery?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<EntityNotFoundException<Delivery>>()
            .WithMessage($"*{deliveryId}*");

        _deliveryRepositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowEntityNotFoundException_WhenMaterialNotFound()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var materialId = Guid.NewGuid();
        var delivery = DeliveryBuilder.Given().WithId(deliveryId).Build();

        var command = new UpdateDeliveryCommand(
            deliveryId,
            DateTime.UtcNow,
            new[] { new DeliveryItemDto(materialId, 10m) });

        _deliveryRepositoryMock.Setup(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(delivery);
        _materialRepositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Material?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<EntityNotFoundException<Material>>()
            .WithMessage($"*{materialId}*");
    }
}
