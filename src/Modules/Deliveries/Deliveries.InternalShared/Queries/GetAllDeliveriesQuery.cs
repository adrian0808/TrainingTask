using Common.Application.Cqrs;
using Deliveries.Shared.Dtos;

namespace Deliveries.InternalShared.Queries;

/// <summary>
/// Zapytanie pobierające listę dostaw.
/// </summary>
/// <param name="Status">Opcjonalny filtr po statusie (null = wszystkie).</param>
/// <param name="IncludeCancelled">Czy zwracać anulowane dostawy.</param>
public record GetAllDeliveriesQuery(string? Status = null, bool IncludeCancelled = true) : IQuery<IReadOnlyList<DeliveryDto>>;
