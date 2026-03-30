using Common.Domain.Exceptions;
using Customers.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Customers.Tests.Domain.ValueObjects;

public class AddressTests
{
    [Theory]
    [InlineData("ul. Marszałkowska 1", "Warszawa", "00-001")]
    [InlineData("al. Niepodległości 10", "Poznań", "61-001")]
    [InlineData("Testowa 1", "Kraków", "30-001")] // bez prefiksu – dodaje "ul."
    [InlineData("pl. Centralny 5", "Gdańsk", "80-001")]
    public void Constructor_WithValidAddress_ShouldCreateAddress(string street, string city, string postalCode)
    {
        var address = new Address(street, city, postalCode);

        address.Street.Should().NotBeNullOrWhiteSpace();
        address.City.Should().Be(city.Trim());
        address.PostalCode.Should().MatchRegex(@"^\d{2}-\d{3}$");
    }

    [Fact]
    public void Constructor_WithoutStreetPrefix_ShouldAddUlPrefix()
    {
        var address = new Address("Testowa 1", "Warszawa", "00-001");

        address.Street.Should().Be("ul. Testowa 1");
    }

    [Fact]
    public void Constructor_WithPostalCodeWithoutDash_ShouldNormalizeToXX_XXX()
    {
        var address = new Address("ul. Testowa 1", "Warszawa", "00001");

        address.PostalCode.Should().Be("00-001");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyStreet_ShouldThrowEmptyValueException(string? street)
    {
        var act = () => new Address(street!, "Warszawa", "00-001");

        act.Should().Throw<EmptyValueException>().WithMessage("*Ulica*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyCity_ShouldThrowEmptyValueException(string? city)
    {
        var act = () => new Address("ul. Testowa 1", city!, "00-001");

        act.Should().Throw<EmptyValueException>().WithMessage("*Miasto*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyPostalCode_ShouldThrowEmptyValueException(string? postalCode)
    {
        var act = () => new Address("ul. Testowa 1", "Warszawa", postalCode!);

        act.Should().Throw<EmptyValueException>().WithMessage("*Kod pocztowy*");
    }

    [Theory]
    [InlineData("1234")]
    [InlineData("00-0011")]
    [InlineData("0-001")]
    [InlineData("abc-def")]
    public void Constructor_WithInvalidPostalCode_ShouldThrowInvalidFormatException(string postalCode)
    {
        var act = () => new Address("ul. Testowa 1", "Warszawa", postalCode);

        act.Should().Throw<InvalidFormatException>()
            .WithMessage("*XX-XXX*")
            .Where(ex => ex.ParameterName == "postalCode");
    }

    [Fact]
    public void Constructor_WithCityTooShort_ShouldThrowInvalidFormatException()
    {
        var act = () => new Address("ul. Testowa 1", "A", "00-001");

        act.Should().Throw<InvalidFormatException>()
            .WithMessage("*2 znaki*")
            .Where(ex => ex.ParameterName == "city");
    }

    [Fact]
    public void Constructor_WithStreetOnlyPrefix_ShouldThrowInvalidFormatException()
    {
        var act = () => new Address("ul.", "Warszawa", "00-001");

        act.Should().Throw<InvalidFormatException>()
            .WithMessage("*nazwę*")
            .Where(ex => ex.ParameterName == "street");
    }

    [Fact]
    public void ToString_ShouldReturnFormattedAddress()
    {
        var address = new Address("ul. Testowa 1", "Warszawa", "00-001");

        address.ToString().Should().Be("ul. Testowa 1, 00-001 Warszawa");
    }
}
