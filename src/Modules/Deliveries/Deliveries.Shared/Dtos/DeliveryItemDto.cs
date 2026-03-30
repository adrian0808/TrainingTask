namespace Deliveries.Shared.Dtos;

/// <summary>
/// DTO pozycji dostawy.
/// </summary>
/// <param name="MaterialId">Identyfikator surowca.</param>
/// <param name="Quantity">Ilość.</param>
public record DeliveryItemDto(Guid MaterialId, decimal Quantity);
