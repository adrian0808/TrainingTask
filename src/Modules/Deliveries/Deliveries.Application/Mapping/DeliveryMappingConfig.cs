using Deliveries.Domain;
using Deliveries.Domain.Models;
using Deliveries.Shared.Dtos;
using Mapster;

namespace Deliveries.Application.Mapping;

/// <summary>
/// Konfiguracja Mapster: Delivery (domena) → DeliveryDto.
/// </summary>
public sealed class DeliveryMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<DeliveryItem, DeliveryItemDto>()
            .Map(d => d.MaterialId, s => s.MaterialId)
            .Map(d => d.Quantity, s => s.Quantity);

        config.NewConfig<Delivery, DeliveryDto>()
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(d => d.Items, s => s.Items);
    }
}
