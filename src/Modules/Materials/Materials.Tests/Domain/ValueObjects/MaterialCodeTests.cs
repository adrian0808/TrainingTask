using Common.Domain.Exceptions;
using FluentAssertions;
using Materials.Domain.ValueObjects;
using Xunit;

namespace Materials.Tests.Domain.ValueObjects;

public class MaterialCodeTests
{
    [Fact]
    public void Constructor_WithValidCode_ShouldCreateMaterialCode()
    {
        // Arrange
        var validCode = "CU-001";

        // Act
        var materialCode = new MaterialCode(validCode);

        // Assert
        materialCode.Value.Should().Be(validCode);
    }

    [Fact]
    public void Constructor_WithValidCodeWithUnderscore_ShouldCreateMaterialCode()
    {
        // Arrange
        var validCode = "AL_002";

        // Act
        var materialCode = new MaterialCode(validCode);

        // Assert
        materialCode.Value.Should().Be(validCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyCode_ShouldThrowEmptyValueException(string? emptyCode)
    {
        // Act & Assert
        var act = () => new MaterialCode(emptyCode!);

        act.Should().Throw<EmptyValueException>()
           .WithMessage("*Kod surowca nie może być pusty*")
           .Where(ex => ex.ParameterName == "value");
    }

    [Fact]
    public void Constructor_WithCodeExceeding50Characters_ShouldThrowInvalidFormatException()
    {
        // Arrange
        var longCode = new string('A', 51);

        // Act & Assert
        var act = () => new MaterialCode(longCode);

        act.Should().Throw<InvalidFormatException>()
           .WithMessage("*nie może przekraczać 50 znaków*")
           .Where(ex => ex.ParameterName == "value");
    }

    [Theory]
    [InlineData("CU@001")]
    [InlineData("AL 002")]
    [InlineData("MAT#123")]
    public void Constructor_WithInvalidCharacters_ShouldThrowInvalidFormatException(string invalidCode)
    {
        // Act & Assert
        var act = () => new MaterialCode(invalidCode);

        act.Should().Throw<InvalidFormatException>()
           .WithMessage("*tylko litery, cyfry, myślnik i podkreślenie*")
           .Where(ex => ex.ParameterName == "value");
    }

    [Fact]
    public void Constructor_ShouldTrimWhitespace_WhenValidCodeWithSpaces()
    {
        // Arrange
        var codeWithSpaces = "  CU-001  ";

        // Act
        var materialCode = new MaterialCode(codeWithSpaces);

        // Assert
        materialCode.Value.Should().Be("CU-001");
    }

    [Fact]
    public void Equals_WithSameCode_ShouldReturnTrue()
    {
        // Arrange
        var code = "CU-001";
        var materialCode1 = new MaterialCode(code);
        var materialCode2 = new MaterialCode(code);

        // Act & Assert
        materialCode1.Should().Be(materialCode2);
        materialCode1.Equals(materialCode2).Should().BeTrue();
        (materialCode1 == materialCode2).Should().BeTrue();
        (materialCode1 != materialCode2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentCode_ShouldReturnFalse()
    {
        // Arrange
        var materialCode1 = new MaterialCode("CU-001");
        var materialCode2 = new MaterialCode("AL-002");

        // Act & Assert
        materialCode1.Should().NotBe(materialCode2);
        materialCode1.Equals(materialCode2).Should().BeFalse();
        (materialCode1 == materialCode2).Should().BeFalse();
        (materialCode1 != materialCode2).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_WithSameCode_ShouldReturnSameHashCode()
    {
        // Arrange
        var code = "CU-001";
        var materialCode1 = new MaterialCode(code);
        var materialCode2 = new MaterialCode(code);

        // Act & Assert
        materialCode1.GetHashCode().Should().Be(materialCode2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnCodeValue()
    {
        // Arrange
        var codeValue = "CU-001";
        var materialCode = new MaterialCode(codeValue);

        // Act & Assert
        materialCode.ToString().Should().Be(codeValue);
    }
}
