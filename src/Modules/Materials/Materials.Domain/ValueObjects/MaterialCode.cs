using Common.Domain.Exceptions;

namespace Materials.Domain.ValueObjects;

/// <summary>
/// Value object reprezentujący unikalny kod surowca (identyfikator biznesowy).
/// Dozwolone: litery, cyfry, myślnik; nie może być pusty.
/// </summary>
public sealed class MaterialCode
{
    /// <summary>Wartość kodu surowca.</summary>
    public string Value { get; }

    /// <summary>
    /// Tworzy kod surowca. Rzuca wyjątek, gdy wartość jest pusta lub ma nieprawidłowy format.
    /// </summary>
    /// <param name="value">Kod surowca (np. CU-001, AL-002).</param>
    public MaterialCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmptyValueException(nameof(value), "Kod surowca nie może być pusty.");

        var trimmed = value.Trim();
        if (trimmed.Length > 50)
            throw new InvalidFormatException(nameof(value), "Kod surowca nie może przekraczać 50 znaków.");

        // Dozwolone: litery, cyfry, myślnik, podkreślenie
        if (trimmed.Any(c => !char.IsLetterOrDigit(c) && c != '-' && c != '_'))
            throw new InvalidFormatException(nameof(value), "Kod surowca może zawierać tylko litery, cyfry, myślnik i podkreślenie.");

        Value = trimmed;
    }

    public override bool Equals(object? obj) => obj is MaterialCode other && Value == other.Value;

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value;

    public static bool operator ==(MaterialCode? left, MaterialCode? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(MaterialCode? left, MaterialCode? right) => !(left == right);
}
