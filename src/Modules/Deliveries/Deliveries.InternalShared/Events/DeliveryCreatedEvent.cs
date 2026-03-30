using Common.Domain.Events;
using Deliveries.Shared.Dtos;

namespace Deliveries.InternalShared.Events;

/// <summary>
/// Event: dostawa została zarejestrowana.
/// </summary>
/// <param name="DeliveryId">Identyfikator dostawy.</param>
/// <param name="CustomerId">Identyfikator klienta.</param>
/// <param name="DeliveryDate">Data dostawy.</param>
/// <param name="Items">Pozycje dostawy (surowiec + ilość).</param>
public record DeliveryCreatedEvent(
    Guid DeliveryId,
    Guid CustomerId,
    DateTime DeliveryDate,
    IReadOnlyList<DeliveryItemDto> Items
) : EventBase;
