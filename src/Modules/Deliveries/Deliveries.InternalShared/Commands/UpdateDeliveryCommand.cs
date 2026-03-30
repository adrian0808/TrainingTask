using Common.Application.Cqrs;
using Deliveries.Shared.Dtos;

namespace Deliveries.InternalShared.Commands;

/// <summary>
/// Komenda aktualizacji dostawy.
/// </summary>
/// <param name="Id">Identyfikator dostawy do aktualizacji.</param>
/// <param name="DeliveryDate">Nowa data dostawy.</param>
/// <param name="Items">Nowe pozycje dostawy.</param>
public record UpdateDeliveryCommand(
    Guid Id,
    DateTime DeliveryDate,
    IEnumerable<DeliveryItemDto> Items) : ICommand;
