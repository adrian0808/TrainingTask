using Common.Domain.Entities;

namespace Deliveries.Domain.Models;

/// <summary>
/// Pozycja dostawy – surowiec z ilością. Encja wewnątrz agregatu Delivery.
/// </summary>
public sealed class DeliveryItem : BaseEntity
{
    /// <summary>Identyfikator surowca (referencja do Materials).</summary>
    public Guid MaterialId { get; }

    /// <summary>Ilość dostarczonego surowca (musi być &gt; 0).</summary>
    public decimal Quantity { get; }

    private DeliveryItem() { }

    internal DeliveryItem(Guid id, Guid materialId, decimal quantity)
        : base(id)
    {
        MaterialId = materialId;
        Quantity = quantity;
    }
}
