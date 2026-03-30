using Common.Domain.Exceptions;
using Customers.Domain.Models;
using Customers.Domain.ValueObjects;
using Customers.InternalShared.Events;
using Customers.Tests.Builders;
using Customers.Tests.TestHelpers;
using FluentAssertions;
using Xunit;

namespace Customers.Tests.Domain.Models;

public class CustomerTests
{
    [Fact]
    public void Ctor_ShouldCreateCustomer_WhenValidInputPassed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var customer = CustomerBuilder.Given().WithId(id).Build();

        // Assert
        customer.Id.Should().Be(id);
        customer.FirstName.Should().Be("Jan");
        customer.LastName.Should().Be("Kowalski");
        customer.Pesel.Should().NotBeNull();
        customer.PhoneNumber.Should().NotBeNull();
        customer.Address.Should().NotBeNull();
        customer.Email.Should().NotBeNull();
    }

    [Fact]
    public void Ctor_ShouldTrimFirstAndLastName_WhenWhitespacePassed()
    {
        // Arrange & Act
        var customer = CustomerBuilder.Given()
            .WithFirstName("  Jan  ")
            .WithLastName("  Kowalski  ")
            .Build();

        // Assert
        customer.FirstName.Should().Be("Jan");
        customer.LastName.Should().Be("Kowalski");
    }

    [Fact]
    public void Ctor_ShouldPublishCustomerCreated_WhenValidInputPassed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var customer = CustomerBuilder.Given().WithId(id).Build();

        // Assert
        customer.Events.Should().HaveCount(1);
        customer.Events.First().Should().BeOfType<CustomerCreatedEvent>();
        var createdEvent = (CustomerCreatedEvent)customer.Events.First();
        createdEvent.CustomerId.Should().Be(id);
        createdEvent.FirstName.Should().Be("Jan");
        createdEvent.LastName.Should().Be("Kowalski");
        createdEvent.Street.Should().Be("ul. Testowa 1");
        createdEvent.City.Should().Be("Warszawa");
        createdEvent.PostalCode.Should().Be("00-001");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Ctor_ShouldThrowEmptyValueException_WhenFirstNameIsEmpty(string? invalidFirstName)
    {
        // Act
        Action act = () => _ = new Customer(
            Guid.NewGuid(),
            invalidFirstName!,
            "Kowalski",
            new Pesel(ValidPeselGenerator.GetValidPesel()),
            new PhoneNumber("+48123456789"),
            new Address("ul. Testowa 1", "Warszawa", "00-001"),
            new Email("jan.kowalski@example.com")
        );

        // Assert
        act.Should().Throw<EmptyValueException>()
           .WithMessage("First name cannot be empty.")
           .And.ParameterName.Should().Be("firstName");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Ctor_ShouldThrowEmptyValueException_WhenLastNameIsEmpty(string? invalidLastName)
    {
        // Act
        Action act = () => _ = new Customer(
            Guid.NewGuid(),
            "Jan",
            invalidLastName!,
            new Pesel(ValidPeselGenerator.GetValidPesel()),
            new PhoneNumber("+48123456789"),
            new Address("ul. Testowa 1", "Warszawa", "00-001"),
            new Email("jan.kowalski@example.com")
        );

        // Assert
        act.Should().Throw<EmptyValueException>()
           .WithMessage("Last name cannot be empty.")
           .And.ParameterName.Should().Be("lastName");
    }

    [Fact]
    public void Rename_ShouldUpdateNames_WhenValidNamesPassed()
    {
        // Arrange
        var customer = CustomerBuilder.Given().Build();

        // Act
        customer.Rename("Piotr", "Nowak");

        // Assert
        customer.FirstName.Should().Be("Piotr");
        customer.LastName.Should().Be("Nowak");
    }

    [Fact]
    public void Rename_ShouldTrimNames_WhenWhitespacePassed()
    {
        // Arrange
        var customer = CustomerBuilder.Given().Build();

        // Act
        customer.Rename("  Piotr  ", "  Nowak  ");

        // Assert
        customer.FirstName.Should().Be("Piotr");
        customer.LastName.Should().Be("Nowak");
    }

    [Theory]
    [InlineData("", "Nowak")]
    [InlineData("   ", "Nowak")]
    [InlineData(null, "Nowak")]
    [InlineData("Piotr", "")]
    [InlineData("Piotr", "   ")]
    [InlineData("Piotr", null)]
    public void Rename_ShouldThrowEmptyValueException_WhenRequiredFieldsAreEmpty(string? firstName, string? lastName)
    {
        // Arrange
        var customer = CustomerBuilder.Given().Build();

        // Act
        Action act = () => customer.Rename(firstName!, lastName!);

        // Assert
        act.Should().Throw<EmptyValueException>();
    }

    [Fact]
    public void UpdatePhoneNumber_ShouldUpdatePhoneNumber_WhenValidPhoneNumberPassed()
    {
        // Arrange
        var customer = CustomerBuilder.Given().Build();
        var newPhoneNumber = new PhoneNumber("+48987654321");

        // Act
        customer.UpdatePhoneNumber(newPhoneNumber);

        // Assert
        customer.PhoneNumber.Should().Be(newPhoneNumber);
    }

    [Fact]
    public void UpdateEmail_ShouldUpdateEmail_WhenValidEmailPassed()
    {
        // Arrange
        var customer = CustomerBuilder.Given().Build();
        var newEmail = new Email("piotr.nowak@example.com");

        // Act
        customer.UpdateEmail(newEmail);

        // Assert
        customer.Email.Should().Be(newEmail);
    }

    [Fact]
    public void UpdateAddress_ShouldUpdateAddressAndPublishEvent_WhenValidAddressPassed()
    {
        // Arrange
        var customer = CustomerBuilder.Given().Build();
        var oldAddress = customer.Address;
        var newAddress = new Address("ul. Nowa 5", "Kraków", "30-001");
        customer.ClearEvents();

        // Act
        customer.UpdateAddress(newAddress);

        // Assert
        customer.Address.Should().Be(newAddress);
        customer.Events.Should().HaveCount(1);
        var addressChangedEvent = (CustomerAddressChangedEvent)customer.Events.First();
        addressChangedEvent.CustomerId.Should().Be(customer.Id);
        addressChangedEvent.OldStreet.Should().Be(oldAddress.Street);
        addressChangedEvent.NewStreet.Should().Be(newAddress.Street);
    }

    [Fact]
    public void MarkAsDeleted_ShouldPublishCustomerDeleted_WhenCalled()
    {
        // Arrange
        var customer = CustomerBuilder.Given().Build();
        customer.ClearEvents();

        // Act
        customer.MarkAsDeleted();

        // Assert
        customer.Events.Should().HaveCount(1);
        ((CustomerDeletedEvent)customer.Events.First()).CustomerId.Should().Be(customer.Id);
    }

    [Fact]
    public void ClearEvents_ShouldRemoveAllEvents_WhenCalled()
    {
        // Arrange
        var customer = CustomerBuilder.Given().Build();

        // Act
        customer.ClearEvents();

        // Assert
        customer.Events.Should().BeEmpty();
    }
}