namespace Common.Domain.Events;

/// <summary>
/// Bazowa klasa dla eventów. Zapewnia Id i OccurredOn.
/// </summary>
public abstract record EventBase : IEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
