using Common.Application.Cqrs;
using Deliveries.Shared.Dtos;

namespace Deliveries.InternalShared.Queries;

/// <summary>
/// Zapytanie pobierające dostawę po identyfikatorze.
/// </summary>
/// <param name="Id">Identyfikator dostawy.</param>
public record GetDeliveryByIdQuery(Guid Id) : IQuery<DeliveryDto?>;
