using Deliveries.Application.Mapping;
using Deliveries.Application.Queries;
using Deliveries.Domain.Models;
using Deliveries.Domain.Repositories;
using Deliveries.InternalShared.Queries;
using Deliveries.Shared.Dtos;
using Deliveries.Tests.Builders;
using FluentAssertions;
using Mapster;
using Moq;
using Xunit;

namespace Deliveries.Tests.Application.Queries;

public class GetDeliveryByIdQueryHandlerTests
{
    private readonly Mock<IDeliveryRepository> _repositoryMock;
    private readonly GetDeliveryByIdQueryHandler _handler;

    public GetDeliveryByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IDeliveryRepository>();
        _handler = new GetDeliveryByIdQueryHandler(_repositoryMock.Object);

        new DeliveryMappingConfig().Register(TypeAdapterConfig.GlobalSettings);
    }

    [Fact]
    public async Task Handle_ShouldReturnDeliveryDto_WhenDeliveryExists()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var materialId = Guid.NewGuid();
        var delivery = DeliveryBuilder.Given()
            .WithId(deliveryId)
            .WithCustomerId(customerId)
            .WithSingleItem(materialId, 10.5m)
            .Build();
        var query = new GetDeliveryByIdQuery(deliveryId);

        _repositoryMock.Setup(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(delivery);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(deliveryId);
        result.CustomerId.Should().Be(customerId);
        result.Status.Should().Be("Registered");
        result.Items.Should().HaveCount(1);
        result.Items.First().MaterialId.Should().Be(materialId);
        result.Items.First().Quantity.Should().Be(10.5m);
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenDeliveryNotFound()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var query = new GetDeliveryByIdQuery(deliveryId);

        _repositoryMock.Setup(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Delivery?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryWithCorrectId_WhenHandlingQuery()
    {
        // Arrange
        var deliveryId = Guid.NewGuid();
        var query = new GetDeliveryByIdQuery(deliveryId);

        _repositoryMock.Setup(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Delivery?)null);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.GetByIdAsync(deliveryId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
