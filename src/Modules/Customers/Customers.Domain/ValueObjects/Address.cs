using System.Text.RegularExpressions;
using Common.Domain.Exceptions;

namespace Customers.Domain.ValueObjects;

/// <summary>
/// Value object reprezentujący adres zamieszkania (ulica, miasto, kod pocztowy).
/// Waliduje format polskiego adresu: prefiks ulicy, kod pocztowy XX-XXX, miasto.
/// </summary>
public sealed class Address
{
    private static readonly string[] StreetPrefixes = { "ul.", "al.", "os.", "pl.", "skwer", "bulw.", "rondo" };
    private static readonly Regex PostalCodeRegex = new(@"^\d{2}-\d{3}$", RegexOptions.Compiled);

    /// <summary>Ulica i numer (z prefiksem: ul., al., os. itd.).</summary>
    public string Street { get; }

    /// <summary>Miasto.</summary>
    public string City { get; }

    /// <summary>Kod pocztowy (format XX-XXX).</summary>
    public string PostalCode { get; }

    /// <summary>
    /// Tworzy adres. Ulica otrzymuje prefiks "ul." gdy brak; kod pocztowy musi być XX-XXX; miasto min. 2 znaki.
    /// </summary>
    /// <param name="street">Ulica i numer (np. "ul. Testowa 1" lub "Testowa 1" → "ul. Testowa 1").</param>
    /// <param name="city">Miasto (min. 2 znaki).</param>
    /// <param name="postalCode">Kod pocztowy (format XX-XXX, np. 00-001).</param>
    public Address(string street, string city, string postalCode)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new EmptyValueException(nameof(street), "Ulica nie może być pusta.");
        if (string.IsNullOrWhiteSpace(city))
            throw new EmptyValueException(nameof(city), "Miasto nie może być puste.");
        if (string.IsNullOrWhiteSpace(postalCode))
            throw new EmptyValueException(nameof(postalCode), "Kod pocztowy nie może być pusty.");

        var trimmedStreet = street.Trim();
        var trimmedCity = city.Trim();
        var trimmedPostalCode = postalCode.Trim().Replace(" ", "");

        // Prefiks ulicy – jeśli brak, dodaj "ul."
        if (!StreetPrefixes.Any(p => trimmedStreet.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            trimmedStreet = "ul. " + trimmedStreet;

        // Kod pocztowy – format XX-XXX; akceptujemy też XXXXX i normalizujemy
        if (Regex.IsMatch(trimmedPostalCode, @"^\d{5}$"))
            trimmedPostalCode = trimmedPostalCode[..2] + "-" + trimmedPostalCode[2..];

        if (!PostalCodeRegex.IsMatch(trimmedPostalCode))
            throw new InvalidFormatException(nameof(postalCode), "Kod pocztowy musi mieć format XX-XXX (np. 00-001).");

        // Miasto – min. 2 znaki (najkrótsze polskie miasta)
        if (trimmedCity.Length < 2)
            throw new InvalidFormatException(nameof(city), "Nazwa miasta musi mieć co najmniej 2 znaki.");

        // Ulica – po prefiksie musi być nazwa (nie tylko prefiks)
        var matchingPrefix = StreetPrefixes.FirstOrDefault(p => trimmedStreet.StartsWith(p, StringComparison.OrdinalIgnoreCase)) ?? "ul.";
        var contentAfterPrefix = trimmedStreet[matchingPrefix.Length..].Trim();
        if (string.IsNullOrWhiteSpace(contentAfterPrefix))
            throw new InvalidFormatException(nameof(street), "Ulica musi zawierać nazwę (np. ul. Marszałkowska 1).");

        Street = trimmedStreet;
        City = trimmedCity;
        PostalCode = trimmedPostalCode;
    }

    public override bool Equals(object? obj) =>
        obj is Address other &&
        Street == other.Street &&
        City == other.City &&
        PostalCode == other.PostalCode;

    public override int GetHashCode() => HashCode.Combine(Street, City, PostalCode);

    public override string ToString() => $"{Street}, {PostalCode} {City}";

    public static bool operator ==(Address? left, Address? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(Address? left, Address? right) => !(left == right);
}
