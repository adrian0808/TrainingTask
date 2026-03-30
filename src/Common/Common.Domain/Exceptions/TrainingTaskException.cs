namespace Common.Domain.Exceptions;

/// <summary>
/// Klasa bazowa dla wyjątków aplikacji i domeny. Łap w middleware dla spójnej obsługi.
/// </summary>
public abstract class TrainingTaskException : Exception
{
    /// <summary>
    /// Inicjalizuje wyjątek komunikatem.
    /// </summary>
    /// <param name="message">Komunikat błędu.</param>
    protected TrainingTaskException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Inicjalizuje wyjątek komunikatem i wyjątkiem wewnętrznym.
    /// </summary>
    /// <param name="message">Komunikat błędu.</param>
    /// <param name="innerException">Wyjątek wewnętrzny.</param>
    protected TrainingTaskException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
