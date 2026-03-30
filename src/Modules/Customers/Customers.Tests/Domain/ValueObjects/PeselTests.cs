using Common.Domain.Exceptions;
using Customers.Domain.ValueObjects;
using Customers.Tests.TestHelpers;
using FluentAssertions;
using Xunit;

namespace Customers.Tests.Domain.ValueObjects;

public class PeselTests
{
    [Fact]
    public void Constructor_WithValidPesel_ShouldCreatePesel()
    {
        // Arrange
        var validPesel = ValidPeselGenerator.GetValidPesel();
        
        // Act
        var pesel = new Pesel(validPesel);

        // Assert
        pesel.Value.Should().Be(validPesel);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyPesel_ShouldThrowEmptyValueException(string? emptyPesel)
    {
        // Act & Assert
        var act = () => new Pesel(emptyPesel!);

        act.Should().Throw<EmptyValueException>()
           .WithMessage("*PESEL nie może być pusty*")
           .Where(ex => ex.ParameterName == "value");
    }

    [Theory]
    [InlineData("1234567890")] // Za krótki
    [InlineData("123456789012")] // Za długi
    [InlineData("1234567890a")] // Zawiera literę
    [InlineData("12345-67890")] // Zawiera znak specjalny
    public void Constructor_WithInvalidPesel_ShouldThrowInvalidFormatException(string invalidPesel)
    {
        // Act & Assert
        var act = () => new Pesel(invalidPesel);

        act.Should().Throw<InvalidFormatException>()
           .Where(ex => ex.ParameterName == "value");
    }

    [Fact]
    public void Equals_WithSamePesel_ShouldReturnTrue()
    {
        // Arrange
        var validPesel = ValidPeselGenerator.GetValidPesel();
        var pesel1 = new Pesel(validPesel);
        var pesel2 = new Pesel(validPesel);

        // Act & Assert
        pesel1.Should().Be(pesel2);
        pesel1.Equals(pesel2).Should().BeTrue();
        (pesel1 == pesel2).Should().BeTrue();
        (pesel1 != pesel2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentPesel_ShouldReturnFalse()
    {
        // Arrange
        var pesel1 = new Pesel(ValidPeselGenerator.GenerateValidPesel("8001010012"));
        var pesel2 = new Pesel(ValidPeselGenerator.GenerateValidPesel("9001010012"));

        // Act & Assert
        pesel1.Should().NotBe(pesel2);
        pesel1.Equals(pesel2).Should().BeFalse();
        (pesel1 == pesel2).Should().BeFalse();
        (pesel1 != pesel2).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_WithSamePesel_ShouldReturnSameHashCode()
    {
        // Arrange
        var validPesel = ValidPeselGenerator.GetValidPesel();
        var pesel1 = new Pesel(validPesel);
        var pesel2 = new Pesel(validPesel);

        // Act & Assert
        pesel1.GetHashCode().Should().Be(pesel2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnPeselValue()
    {
        // Arrange
        var peselValue = ValidPeselGenerator.GetValidPesel();
        var pesel = new Pesel(peselValue);

        // Act & Assert
        pesel.ToString().Should().Be(peselValue);
    }
}