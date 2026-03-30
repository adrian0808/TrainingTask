using Common.Domain.Events;

namespace Common.Domain.Entities;

/// <summary>
/// Korzeń agregatu. Wszystkie zmiany w agregacie przechodzą przez korzeń.
/// </summary>
public abstract class AggregateRoot : BaseEntity
{
    private readonly List<IEvent> _events = new();

    /// <summary>
    /// Kolekcja eventów dodanych do agregatu, nieopublikowanych jeszcze (np. do Outbox / RabbitMQ).
    /// </summary>
    public IReadOnlyCollection<IEvent> Events => _events.AsReadOnly();

    /// <summary>
    /// Konstruktor bezparametrowy na potrzeby persystencji (np. EF Core).
    /// </summary>
    protected AggregateRoot() { }

    /// <summary>
    /// Inicjalizuje korzeń agregatu podanym identyfikatorem.
    /// </summary>
    /// <param name="id">Unikalny identyfikator agregatu.</param>
    protected AggregateRoot(Guid id) : base(id) { }

    /// <summary>
    /// Dodaje event do kolekcji. Eventy są publikowane po zapisaniu zmian (np. przez Outbox).
    /// </summary>
    /// <param name="event">Event do dodania.</param>
    protected void AddEvent(IEvent @event)
    {
        _events.Add(@event);
    }

    /// <summary>
    /// Czyści kolekcję eventów (po publikacji).
    /// </summary>
    public void ClearEvents()
    {
        _events.Clear();
    }
}
