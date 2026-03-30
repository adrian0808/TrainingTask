using Common.Domain.Exceptions;

namespace Customers.Domain.ValueObjects;

/// <summary>
/// Value object dla polskiego PESEL (11 cyfr z walidacją sumy kontrolnej).
/// </summary>
public sealed class Pesel
{
    private static readonly int[] Weights = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };

    /// <summary>Wartość PESEL (11 cyfr).</summary>
    public string Value { get; }

    /// <summary>
    /// Tworzy PESEL. Rzuca wyjątek, gdy wartość nie ma 11 cyfr lub nie przechodzi sumy kontrolnej.
    /// </summary>
    /// <param name="value">Numer PESEL.</param>
    public Pesel(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmptyValueException(nameof(value), "PESEL nie może być pusty.");

        var trimmed = value.Trim();
        if (trimmed.Length != 11)
            throw new InvalidFormatException(nameof(value), "PESEL musi mieć 11 cyfr.");
        if (trimmed.Any(c => !char.IsDigit(c)))
            throw new InvalidFormatException(nameof(value), "PESEL może zawierać tylko cyfry.");

        if (!ValidateChecksum(trimmed))
            throw new InvalidFormatException(nameof(value), "Nieprawidłowa suma kontrolna PESEL.");

        Value = trimmed;
    }

    private static bool ValidateChecksum(string pesel)
    {
        int sum = 0;
        for (int i = 0; i < 10; i++)
            sum += (pesel[i] - '0') * Weights[i];
        int checkDigit = (10 - (sum % 10)) % 10;
        return checkDigit == (pesel[10] - '0');
    }

    public override bool Equals(object? obj) => obj is Pesel other && Value == other.Value;

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value;

    public static bool operator ==(Pesel? left, Pesel? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(Pesel? left, Pesel? right) => !(left == right);
}
