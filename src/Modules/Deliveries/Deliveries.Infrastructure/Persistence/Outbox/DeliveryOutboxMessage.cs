using Common.Domain.Outbox;

namespace Deliveries.Infrastructure.Persistence.Outbox;

/// <summary>
/// Wpis Outbox modułu Deliveries – eventy domenowe do wysłania do RabbitMQ (w tej samej transakcji co zmiany w dostawach).
/// </summary>
public sealed class DeliveryOutboxMessage : OutboxMessageBase
{
}
