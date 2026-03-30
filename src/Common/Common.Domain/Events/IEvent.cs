namespace Common.Domain.Events;

/// <summary>
/// Interfejs dla eventów – ważne zmiany w systemie komunikowane do innych części (np. przez RabbitMQ).
/// </summary>
public interface IEvent
{
    Guid Id { get; }
    DateTime OccurredOn { get; }
}
