using Common.Domain.Events;
using Deliveries.Shared.Dtos;

namespace Deliveries.InternalShared.Events;

/// <summary>
/// Event: dostawa została anulowana.
/// </summary>
/// <param name="DeliveryId">Identyfikator dostawy.</param>
/// <param name="CustomerId">Identyfikator klienta.</param>
/// <param name="Items">Pozycje dostawy (surowiec + ilość).</param>
public record DeliveryCancelledEvent(
    Guid DeliveryId,
    Guid CustomerId,
    IReadOnlyList<DeliveryItemDto> Items
) : EventBase;
