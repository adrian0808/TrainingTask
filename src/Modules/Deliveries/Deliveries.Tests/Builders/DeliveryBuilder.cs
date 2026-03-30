using Deliveries.Domain.Models;
using Materials.Tests.Builders;

namespace Deliveries.Tests.Builders;

/// <summary>
/// Builder do tworzenia instancji <see cref="Delivery"/> w testach jednostkowych (wzorzec Test Data Builder).
/// </summary>
public class DeliveryBuilder
{
    private Guid _id;
    private Guid _customerId;
    private DateTime _deliveryDate;
    private List<(Guid MaterialId, decimal Quantity)> _items;

    private DeliveryBuilder()
    {
        _id = Guid.NewGuid();
        _customerId = Guid.NewGuid();
        _deliveryDate = DateTime.UtcNow.Date;
        var materialId = Guid.NewGuid();
        _items = new List<(Guid MaterialId, decimal Quantity)> { (materialId, 10.5m) };
    }

    /// <summary>
    /// Punkt wejścia do budowania dostawy z domyślnymi poprawnymi danymi.
    /// </summary>
    public static DeliveryBuilder Given() => new();

    public DeliveryBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public DeliveryBuilder WithCustomerId(Guid customerId)
    {
        _customerId = customerId;
        return this;
    }

    public DeliveryBuilder WithDeliveryDate(DateTime deliveryDate)
    {
        _deliveryDate = deliveryDate;
        return this;
    }

    public DeliveryBuilder WithItems(params (Guid MaterialId, decimal Quantity)[] items)
    {
        _items = items.ToList();
        return this;
    }

    public DeliveryBuilder WithSingleItem(Guid materialId, decimal quantity)
    {
        _items = new List<(Guid MaterialId, decimal Quantity)> { (materialId, quantity) };
        return this;
    }

    public Delivery Build() => new Delivery(_id, _customerId, _deliveryDate, _items);
}
