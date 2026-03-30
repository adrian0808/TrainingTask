using System.Net.Mail;
using Common.Domain.Exceptions;

namespace Customers.Domain.ValueObjects;

/// <summary>
/// Value object reprezentujący adres e-mail. Waliduje format przez MailAddress.
/// </summary>
public sealed class Email
{
    /// <summary>Znormalizowany adres e-mail.</summary>
    public string Value { get; }

    /// <summary>
    /// Tworzy adres e-mail. Rzuca wyjątek, gdy wartość jest null, pusta lub ma nieprawidłowy format.
    /// </summary>
    /// <param name="value">Adres e-mail.</param>
    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmptyValueException(nameof(value), "Adres e-mail nie może być pusty.");

        var trimmed = value.Trim();
        if (!MailAddress.TryCreate(trimmed, out _))
            throw new InvalidFormatException(nameof(value), "Nieprawidłowy format adresu e-mail.");

        Value = trimmed;
    }

    public override bool Equals(object? obj) => obj is Email other && Value == other.Value;

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value;

    public static bool operator ==(Email? left, Email? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(Email? left, Email? right) => !(left == right);
}
