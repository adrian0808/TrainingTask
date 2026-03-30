using Common.Domain.Events;

namespace Deliveries.InternalShared.Events;

/// <summary>
/// Event: dostawa została zmodyfikowana.
/// </summary>
/// <param name="DeliveryId">Identyfikator dostawy.</param>
/// <param name="DeliveryDate">Nowa data dostawy.</param>
/// <param name="ItemCount">Liczba pozycji w dostawie.</param>
public record DeliveryUpdatedEvent(
    Guid DeliveryId,
    DateTime DeliveryDate,
    int ItemCount
) : EventBase;
