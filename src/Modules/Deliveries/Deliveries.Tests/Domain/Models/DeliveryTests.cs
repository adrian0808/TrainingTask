using Common.Domain.Exceptions;
using Deliveries.Domain;
using Deliveries.Domain.Models;
using Deliveries.InternalShared.Events;
using Deliveries.Tests.Builders;
using FluentAssertions;
using Xunit;

namespace Deliveries.Tests.Domain.Models;

public class DeliveryTests
{
    [Fact]
    public void Ctor_ShouldCreateDelivery_WhenValidInputPassed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var materialId = Guid.NewGuid();
        var delivery = DeliveryBuilder.Given()
            .WithId(id)
            .WithCustomerId(customerId)
            .WithSingleItem(materialId, 10.5m)
            .Build();

        // Assert
        delivery.Id.Should().Be(id);
        delivery.CustomerId.Should().Be(customerId);
        delivery.Status.Should().Be(DeliveryStatus.Registered);
        delivery.Items.Should().HaveCount(1);
        delivery.Items.First().MaterialId.Should().Be(materialId);
        delivery.Items.First().Quantity.Should().Be(10.5m);
    }

    [Fact]
    public void Ctor_ShouldPublishDeliveryCreated_WhenValidInputPassed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var delivery = DeliveryBuilder.Given().WithId(id).WithCustomerId(customerId).Build();

        // Assert
        delivery.Events.Should().HaveCount(1);
        delivery.Events.First().Should().BeOfType<DeliveryCreatedEvent>();
        var createdEvent = (DeliveryCreatedEvent)delivery.Events.First();
        createdEvent.DeliveryId.Should().Be(id);
        createdEvent.CustomerId.Should().Be(customerId);
        createdEvent.Items.Should().HaveCount(1);
    }

    [Fact]
    public void Ctor_ShouldThrowEmptyValueException_WhenCustomerIdIsEmpty()
    {
        // Act
        Action act = () => _ = DeliveryBuilder.Given().WithCustomerId(Guid.Empty).Build();

        // Assert
        act.Should().Throw<EmptyValueException>()
           .WithMessage("*Identyfikator klienta nie może być pusty*");
    }

    [Fact]
    public void Ctor_ShouldThrowEmptyValueException_WhenItemsIsEmpty()
    {
        // Act
        Action act = () => _ = new Delivery(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, Array.Empty<(Guid, decimal)>());

        // Assert
        act.Should().Throw<EmptyValueException>()
           .WithMessage("*co najmniej jedną pozycję*");
    }

    [Fact]
    public void Ctor_ShouldThrowInvalidFormatException_WhenQuantityIsZeroOrNegative()
    {
        // Act
        Action act = () => _ = DeliveryBuilder.Given().WithSingleItem(Guid.NewGuid(), 0).Build();

        // Assert
        act.Should().Throw<InvalidFormatException>()
           .WithMessage("*Ilość musi być większa od zera*");
    }

    [Fact]
    public void Ctor_ShouldThrowInvalidFormatException_WhenDuplicateMaterialId()
    {
        // Arrange
        var materialId = Guid.NewGuid();

        // Act
        Action act = () => _ = DeliveryBuilder.Given()
            .WithItems((materialId, 10m), (materialId, 20m))
            .Build();

        // Assert
        act.Should().Throw<InvalidFormatException>()
           .WithMessage("*występuje więcej niż raz*");
    }

    [Fact]
    public void Update_ShouldUpdateDeliveryDateAndItems_WhenValidInputPassed()
    {
        // Arrange
        var delivery = DeliveryBuilder.Given().Build();
        var newDate = DateTime.UtcNow.AddDays(1).Date;
        var newMaterialId = Guid.NewGuid();

        // Act
        delivery.Update(newDate, new[] { (newMaterialId, 25m) });

        // Assert
        delivery.DeliveryDate.Should().Be(newDate);
        delivery.Items.Should().HaveCount(1);
        delivery.Items.First().MaterialId.Should().Be(newMaterialId);
        delivery.Items.First().Quantity.Should().Be(25m);
    }

    [Fact]
    public void Update_ShouldPublishDeliveryUpdated_WhenValidInputPassed()
    {
        // Arrange
        var delivery = DeliveryBuilder.Given().Build();
        delivery.ClearEvents();

        // Act
        delivery.Update(DateTime.UtcNow.AddDays(1), new[] { (Guid.NewGuid(), 5m) });

        // Assert
        delivery.Events.Should().HaveCount(1);
        var updatedEvent = (DeliveryUpdatedEvent)delivery.Events.First();
        updatedEvent.DeliveryId.Should().Be(delivery.Id);
        updatedEvent.ItemCount.Should().Be(1);
    }

    [Fact]
    public void Update_ShouldThrowInvalidFormatException_WhenStatusIsNotRegistered()
    {
        // Arrange
        var delivery = DeliveryBuilder.Given().Build();
        delivery.Cancel();

        // Act
        Action act = () => delivery.Update(DateTime.UtcNow, new[] { (Guid.NewGuid(), 5m) });

        // Assert
        act.Should().Throw<InvalidFormatException>()
           .WithMessage("*Modyfikacja możliwa tylko dla dostaw ze statusem Zarejestrowana*");
    }

    [Fact]
    public void Cancel_ShouldSetStatusToCancelled_WhenCalled()
    {
        // Arrange
        var delivery = DeliveryBuilder.Given().Build();

        // Act
        delivery.Cancel();

        // Assert
        delivery.Status.Should().Be(DeliveryStatus.Cancelled);
    }

    [Fact]
    public void Cancel_ShouldPublishDeliveryCancelled_WhenCalled()
    {
        // Arrange
        var delivery = DeliveryBuilder.Given().Build();
        delivery.ClearEvents();

        // Act
        delivery.Cancel();

        // Assert
        delivery.Events.Should().HaveCount(1);
        var cancelledEvent = (DeliveryCancelledEvent)delivery.Events.First();
        cancelledEvent.DeliveryId.Should().Be(delivery.Id);
        cancelledEvent.CustomerId.Should().Be(delivery.CustomerId);
    }

    [Fact]
    public void Cancel_ShouldThrowInvalidFormatException_WhenStatusIsNotRegistered()
    {
        // Arrange
        var delivery = DeliveryBuilder.Given().Build();
        delivery.Cancel();

        // Act
        Action act = () => delivery.Cancel();

        // Assert
        act.Should().Throw<InvalidFormatException>()
           .WithMessage("*Anulowanie możliwe tylko dla dostaw ze statusem Zarejestrowana*");
    }

    [Fact]
    public void ClearEvents_ShouldRemoveAllEvents_WhenCalled()
    {
        // Arrange
        var delivery = DeliveryBuilder.Given().Build();

        // Act
        delivery.ClearEvents();

        // Assert
        delivery.Events.Should().BeEmpty();
    }
}
