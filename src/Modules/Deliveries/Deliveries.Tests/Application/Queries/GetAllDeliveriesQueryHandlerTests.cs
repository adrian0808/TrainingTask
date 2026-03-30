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

public class GetAllDeliveriesQueryHandlerTests
{
    private readonly Mock<IDeliveryRepository> _repositoryMock;
    private readonly GetAllDeliveriesQueryHandler _handler;

    public GetAllDeliveriesQueryHandlerTests()
    {
        _repositoryMock = new Mock<IDeliveryRepository>();
        _handler = new GetAllDeliveriesQueryHandler(_repositoryMock.Object);

        new DeliveryMappingConfig().Register(TypeAdapterConfig.GlobalSettings);
    }

    [Fact]
    public async Task Handle_ShouldReturnAllDeliveries_WhenNoStatusFilter()
    {
        // Arrange
        var delivery1 = DeliveryBuilder.Given().Build();
        var delivery2 = DeliveryBuilder.Given().Build();
        var deliveries = new List<Delivery> { delivery1, delivery2 };
        var query = new GetAllDeliveriesQuery(Status: null);

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(deliveries);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task Handle_ShouldReturnOnlyMatchingStatus_WhenStatusFilterProvided()
    {
        // Arrange
        var delivery1 = DeliveryBuilder.Given().Build();
        var delivery2 = DeliveryBuilder.Given().Build();
        delivery2.Cancel();
        var deliveries = new List<Delivery> { delivery1, delivery2 };
        var query = new GetAllDeliveriesQuery(Status: "Registered");

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(deliveries);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().Status.Should().Be("Registered");
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoDeliveriesExist()
    {
        // Arrange
        var query = new GetAllDeliveriesQuery();

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Delivery>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryGetAllAsync_WhenHandlingQuery()
    {
        // Arrange
        var query = new GetAllDeliveriesQuery();

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Delivery>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
