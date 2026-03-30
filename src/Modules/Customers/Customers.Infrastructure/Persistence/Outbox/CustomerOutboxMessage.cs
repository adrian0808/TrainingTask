using Common.Domain.Outbox;

namespace Customers.Infrastructure.Persistence.Outbox;

/// <summary>
/// Wpis Outbox modułu Customers — eventy domenowe do wysłania do RabbitMQ (w tej samej transakcji co zmiany w klientach).
/// </summary>
public sealed class CustomerOutboxMessage : OutboxMessageBase
{
}
