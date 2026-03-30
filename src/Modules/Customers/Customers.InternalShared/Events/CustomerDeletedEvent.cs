using Common.Domain.Events;

namespace Customers.InternalShared.Events;

/// <summary>
/// Event: klient został usunięty.
/// </summary>
/// <param name="CustomerId">Identyfikator usuniętego klienta.</param>
public record CustomerDeletedEvent(
    Guid CustomerId
) : EventBase;
