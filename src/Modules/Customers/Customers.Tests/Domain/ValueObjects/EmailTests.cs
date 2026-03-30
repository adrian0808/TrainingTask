using Common.Domain.Exceptions;
using Customers.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Customers.Tests.Domain.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user.name@domain.co.uk")]
    [InlineData("test+tag@example.org")]
    [InlineData("123@test.com")]
    public void Constructor_WithValidEmail_ShouldCreateEmail(string validEmail)
    {
        // Act
        var email = new Email(validEmail);

        // Assert
        email.Value.Should().Be(validEmail);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyEmail_ShouldThrowEmptyValueException(string? emptyEmail)
    {
        // Act & Assert
        var act = () => new Email(emptyEmail!);

        act.Should().Throw<EmptyValueException>()
           .WithMessage("*Adres e-mail nie może być pusty*")
           .Where(ex => ex.ParameterName == "value");
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@example.com")]
    [InlineData("test@")]
    [InlineData("test.example.com")]
    public void Ctor_ShouldThrowInvalidFormatException_WhenEmailFormatInvalid(string invalidEmail)
    {
        // Act & Assert
        var act = () => new Email(invalidEmail);

        act.Should().Throw<InvalidFormatException>()
           .WithMessage("*Nieprawidłowy format*")
           .Where(ex => ex.ParameterName == "value");
    }

    [Fact]
    public void Equals_WithSameEmail_ShouldReturnTrue()
    {
        // Arrange
        var email1 = new Email("test@example.com");
        var email2 = new Email("test@example.com");

        // Act & Assert
        email1.Should().Be(email2);
        email1.Equals(email2).Should().BeTrue();
        (email1 == email2).Should().BeTrue();
        (email1 != email2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentEmail_ShouldReturnFalse()
    {
        // Arrange
        var email1 = new Email("test1@example.com");
        var email2 = new Email("test2@example.com");

        // Act & Assert
        email1.Should().NotBe(email2);
        email1.Equals(email2).Should().BeFalse();
        (email1 == email2).Should().BeFalse();
        (email1 != email2).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_WithSameEmail_ShouldReturnSameHashCode()
    {
        // Arrange
        var email1 = new Email("test@example.com");
        var email2 = new Email("test@example.com");

        // Act & Assert
        email1.GetHashCode().Should().Be(email2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnEmailValue()
    {
        // Arrange
        var emailValue = "test@example.com";
        var email = new Email(emailValue);

        // Act & Assert
        email.ToString().Should().Be(emailValue);
    }
}