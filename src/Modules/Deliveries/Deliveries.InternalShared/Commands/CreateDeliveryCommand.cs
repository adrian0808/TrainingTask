using Common.Application.Cqrs;
using Deliveries.Shared.Dtos;

namespace Deliveries.InternalShared.Commands;

/// <summary>
/// Komenda tworzenia nowej dostawy.
/// </summary>
/// <param name="CustomerId">Identyfikator klienta.</param>
/// <param name="DeliveryDate">Data dostawy.</param>
/// <param name="Items">Pozycje dostawy (surowiec + ilość).</param>
public record CreateDeliveryCommand(
    Guid CustomerId,
    DateTime DeliveryDate,
    IEnumerable<DeliveryItemDto> Items) : ICommand<Guid>;
