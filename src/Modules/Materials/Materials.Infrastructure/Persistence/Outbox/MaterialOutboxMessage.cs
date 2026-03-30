using Common.Domain.Outbox;

namespace Materials.Infrastructure.Persistence.Outbox;

/// <summary>
/// Wpis Outbox modułu Materials — eventy domenowe do wysłania do RabbitMQ (w tej samej transakcji co zmiany w surowcach).
/// </summary>
public sealed class MaterialOutboxMessage : OutboxMessageBase
{
}
