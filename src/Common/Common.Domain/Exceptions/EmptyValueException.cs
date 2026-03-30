namespace Common.Domain.Exceptions;

/// <summary>
/// Wyjątek rzucany, gdy wymagany string lub wartość jest null lub pusty (np. puste imię).
/// </summary>
public sealed class EmptyValueException : TrainingTaskException
{
    /// <summary>
    /// Nazwa parametru lub pola, które było puste.
    /// </summary>
    public string? ParameterName { get; }

    /// <summary>
    /// Inicjalizuje wyjątek nazwą parametru i domyślnym komunikatem.
    /// </summary>
    /// <param name="paramName">Nazwa parametru, który był pusty.</param>
    public EmptyValueException(string paramName)
        : base("Value cannot be empty.")
    {
        ParameterName = paramName;
    }

    /// <summary>
    /// Inicjalizuje wyjątek nazwą parametru i własnym komunikatem.
    /// </summary>
    /// <param name="paramName">Nazwa parametru, który był pusty.</param>
    /// <param name="message">Własny komunikat błędu.</param>
    public EmptyValueException(string paramName, string message)
        : base(message)
    {
        ParameterName = paramName;
    }
}
