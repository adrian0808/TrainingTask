namespace Common.Domain.Exceptions;

/// <summary>
/// Wyjątek rzucany przy naruszeniu unikalności (duplikaty). Opcjonalny typ encji pozwala w logach identyfikować agregat.
/// Umożliwia wspólną obsługę w endpointach (409 Conflict).
/// </summary>
public class DuplicateValueException : TrainingTaskException
{
    /// <summary>
    /// Nazwa parametru lub pola, którego wartość jest zduplikowana.
    /// </summary>
    public string? ParameterName { get; }

    /// <summary>
    /// Typ encji/agregatu (dla logów). Opcjonalny – gdy null, używana jest nazwa typu wyjątku.
    /// </summary>
    public Type? EntityType { get; }

    /// <summary>
    /// Nazwa typu encji/agregatu (dla logów).
    /// </summary>
    public virtual string EntityTypeName => EntityType?.Name ?? GetType().Name;

    public DuplicateValueException(string paramName, string message, Type? entityType = null)
        : base(message)
    {
        ParameterName = paramName;
        EntityType = entityType;
    }

    protected DuplicateValueException(string paramName, string message)
        : this(paramName, message, null)
    {
    }
}
