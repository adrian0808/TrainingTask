namespace Deliveries.Shared.Dtos;

/// <summary>
/// DTO reprezentujące dostawę do zwrócenia przez API.
/// </summary>
/// <param name="Id">Identyfikator dostawy.</param>
/// <param name="CustomerId">Identyfikator klienta.</param>
/// <param name="DeliveryDate">Data dostawy.</param>
/// <param name="Status">Status dostawy.</param>
/// <param name="Items">Pozycje dostawy.</param>
public record DeliveryDto(
    Guid Id,
    Guid CustomerId,
    DateTime DeliveryDate,
    string Status,
    IReadOnlyList<DeliveryItemDto> Items);
