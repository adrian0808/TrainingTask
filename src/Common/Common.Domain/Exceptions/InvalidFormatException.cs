namespace Common.Domain.Exceptions;

/// <summary>
/// Wyjątek rzucany, gdy wartość ma nieprawidłowy format (np. nieprawidłowy PESEL, format e-mail).
/// Dla null/empty używaj <see cref="EmptyValueException"/>.
/// </summary>
public sealed class InvalidFormatException : TrainingTaskException
{
    /// <summary>
    /// Nazwa parametru lub pola z nieprawidłową wartością.
    /// </summary>
    public string? ParameterName { get; }

    public InvalidFormatException(string paramName, string message)
        : base(message)
    {
        ParameterName = paramName;
    }
}
