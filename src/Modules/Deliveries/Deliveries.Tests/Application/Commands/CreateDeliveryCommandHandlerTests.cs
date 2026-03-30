using Common.Domain.Exceptions;
using Customers.Domain.Models;
using Customers.Tests.Builders;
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

public class CreateDeliveryCommandHandlerTests
{
    private readonly Mock<IDeliveryRepository> _deliveryRepositoryMock;
    private readonly Mock<Customers.Domain.Repositories.ICustomerRepository> _customerRepositoryMock;
    private readonly Mock<Materials.Domain.Repositories.IMaterialRepository> _materialRepositoryMock;
    private readonly CreateDeliveryCommandHandler _handler;

    public CreateDeliveryCommandHandlerTests()
    {
        _deliveryRepositoryMock = new Mock<IDeliveryRepository>();
        _customerRepositoryMock = new Mock<Customers.Domain.Repositories.ICustomerRepository>();
        _materialRepositoryMock = new Mock<Materials.Domain.Repositories.IMaterialRepository>();
        _handler = new CreateDeliveryCommandHandler(
            _deliveryRepositoryMock.Object,
            _customerRepositoryMock.Object,
            _materialRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateDeliveryAndReturnId_WhenValidCommandPassed()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var materialId = Guid.NewGuid();
        var deliveryDate = DateTime.UtcNow.Date;
        var customer = CustomerBuilder.Given().WithId(customerId).Build();
        var material = MaterialBuilder.Given().WithId(materialId).Build();

        var command = new CreateDeliveryCommand(
            customerId,
            deliveryDate,
            new[] { new DeliveryItemDto(materialId, 10.5m) });

        _customerRepositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        _materialRepositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(material);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        _deliveryRepositoryMock.Verify(x => x.AddAsync(It.Is<Delivery>(d =>
            d.CustomerId == command.CustomerId &&
            d.DeliveryDate == command.DeliveryDate &&
            d.Items.Count == 1 &&
            d.Items.First().MaterialId == materialId &&
            d.Items.First().Quantity == 10.5m
        ), It.IsAny<CancellationToken>()), Times.Once);
        _deliveryRepositoryMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowEntityNotFoundException_WhenCustomerNotFound()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var materialId = Guid.NewGuid();
        var command = new CreateDeliveryCommand(
            customerId,
            DateTime.UtcNow.Date,
            new[] { new DeliveryItemDto(materialId, 10m) });

        _customerRepositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<EntityNotFoundException<Customer>>()
            .WithMessage($"*{customerId}*");

        _deliveryRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Delivery>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowEntityNotFoundException_WhenMaterialNotFound()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var materialId = Guid.NewGuid();
        var customer = CustomerBuilder.Given().WithId(customerId).Build();

        var command = new CreateDeliveryCommand(
            customerId,
            DateTime.UtcNow.Date,
            new[] { new DeliveryItemDto(materialId, 10m) });

        _customerRepositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        _materialRepositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Material?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<EntityNotFoundException<Material>>()
            .WithMessage($"*{materialId}*");

        _deliveryRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Delivery>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowInvalidFormatException_WhenMaterialIsInactive()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var materialId = Guid.NewGuid();
        var customer = CustomerBuilder.Given().WithId(customerId).Build();
        var material = MaterialBuilder.Given().WithId(materialId).WithIsActive(false).Build();

        var command = new CreateDeliveryCommand(
            customerId,
            DateTime.UtcNow.Date,
            new[] { new DeliveryItemDto(materialId, 10m) });

        _customerRepositoryMock.Setup(x => x.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        _materialRepositoryMock.Setup(x => x.GetByIdAsync(materialId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(material);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<InvalidFormatException>()
            .WithMessage("*nieaktywny*");

        _deliveryRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Delivery>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
