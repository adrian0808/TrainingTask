using Common.Domain.Exceptions;

namespace Customers.Domain.ValueObjects;

/// <summary>
/// Value object reprezentujący numer telefonu. Odrzuca null i białe znaki.
/// </summary>
public sealed class PhoneNumber
{
    /// <summary>Wartość numeru telefonu.</summary>
    public string Value { get; }

    /// <summary>
    /// Tworzy numer telefonu. Rzuca wyjątek, gdy wartość jest null lub pusta.
    /// </summary>
    /// <param name="value">Numer telefonu.</param>
    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmptyValueException(nameof(value), "Numer telefonu nie może być pusty.");
        Value = value.Trim();
    }

    public override bool Equals(object? obj) => obj is PhoneNumber other && Value == other.Value;

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value;

    public static bool operator ==(PhoneNumber? left, PhoneNumber? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(PhoneNumber? left, PhoneNumber? right) => !(left == right);
}
