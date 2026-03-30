using Common.Domain.Entities;
using Common.Domain.Exceptions;
using Deliveries.InternalShared.Events;
using Deliveries.Shared.Dtos;

namespace Deliveries.Domain.Models;

/// <summary>
/// Korzeń agregatu dostawy. Reprezentuje jednorazową dostawę surowców przez klienta do punktu skupu.
/// </summary>
public sealed class Delivery : AggregateRoot
{
    /// <summary>Identyfikator klienta (referencja do Customers).</summary>
    public Guid CustomerId { get; private set; }

    /// <summary>Data dostawy.</summary>
    public DateTime DeliveryDate { get; private set; }

    /// <summary>Status dostawy (Registered, Completed, Cancelled).</summary>
    public DeliveryStatus Status { get; private set; }

    /// <summary>Pozycje dostawy (surowiec + ilość).</summary>
    private readonly List<DeliveryItem> _items = new();

    public IReadOnlyCollection<DeliveryItem> Items => _items.AsReadOnly();

    private Delivery() { }

    /// <summary>
    /// Tworzy nową dostawę z podanymi pozycjami.
    /// </summary>
    /// <param name="id">Unikalny identyfikator dostawy.</param>
    /// <param name="customerId">Identyfikator klienta.</param>
    /// <param name="deliveryDate">Data dostawy.</param>
    /// <param name="items">Pozycje dostawy (surowiec + ilość). Nie może być pusta.</param>
    public Delivery(Guid id, Guid customerId, DateTime deliveryDate, IEnumerable<(Guid MaterialId, decimal Quantity)> items)
        : base(id)
    {
        if (customerId == Guid.Empty)
            throw new EmptyValueException(nameof(customerId), "Identyfikator klienta nie może być pusty.");

        CustomerId = customerId;
        DeliveryDate = deliveryDate;
        Status = DeliveryStatus.Registered;

        var itemsList = items.ToList();
        if (itemsList.Count == 0)
            throw new EmptyValueException(nameof(items), "Dostawa musi zawierać co najmniej jedną pozycję.");

        var materialIds = new HashSet<Guid>();
        foreach (var (materialId, quantity) in itemsList)
        {
            if (materialId == Guid.Empty)
                throw new EmptyValueException(nameof(materialId), "Identyfikator surowca nie może być pusty.");

            if (quantity <= 0)
                throw new InvalidFormatException(nameof(quantity), "Ilość musi być większa od zera.");

            if (!materialIds.Add(materialId))
                throw new InvalidFormatException(nameof(materialId), $"Surowiec {materialId} występuje więcej niż raz w dostawie.");

            _items.Add(new DeliveryItem(Guid.NewGuid(), materialId, quantity));
        }

        var itemsDto = _items.Select(i => new DeliveryItemDto(i.MaterialId, i.Quantity)).ToList();
        AddEvent(new DeliveryCreatedEvent(Id, CustomerId, DeliveryDate, itemsDto));
    }

    /// <summary>
    /// Modyfikuje datę dostawy oraz pozycje. Możliwe tylko dla dostaw ze statusem Registered.
    /// </summary>
    /// <param name="deliveryDate">Nowa data dostawy.</param>
    /// <param name="items">Nowe pozycje dostawy (surowiec + ilość). Nie może być pusta.</param>
    public void Update(DateTime deliveryDate, IEnumerable<(Guid MaterialId, decimal Quantity)> items)
    {
        if (Status != DeliveryStatus.Registered)
            throw new InvalidFormatException(nameof(Status), "Modyfikacja możliwa tylko dla dostaw ze statusem Zarejestrowana.");

        DeliveryDate = deliveryDate;

        var itemsList = items.ToList();
        if (itemsList.Count == 0)
            throw new EmptyValueException(nameof(items), "Dostawa musi zawierać co najmniej jedną pozycję.");

        var materialIds = new HashSet<Guid>();
        _items.Clear();

        foreach (var (materialId, quantity) in itemsList)
        {
            if (materialId == Guid.Empty)
                throw new EmptyValueException(nameof(materialId), "Identyfikator surowca nie może być pusty.");

            if (quantity <= 0)
                throw new InvalidFormatException(nameof(quantity), "Ilość musi być większa od zera.");

            if (!materialIds.Add(materialId))
                throw new InvalidFormatException(nameof(materialId), $"Surowiec {materialId} występuje więcej niż raz w dostawie.");

            _items.Add(new DeliveryItem(Guid.NewGuid(), materialId, quantity));
        }

        AddEvent(new DeliveryUpdatedEvent(Id, DeliveryDate, _items.Count));
    }

    /// <summary>
    /// Anuluje dostawę (soft delete). Możliwe tylko dla dostaw ze statusem Registered.
    /// </summary>
    public void Cancel()
    {
        if (Status != DeliveryStatus.Registered)
            throw new InvalidFormatException(nameof(Status), "Anulowanie możliwe tylko dla dostaw ze statusem Zarejestrowana.");

        Status = DeliveryStatus.Cancelled;
        var itemsDto = _items.Select(i => new DeliveryItemDto(i.MaterialId, i.Quantity)).ToList();
        AddEvent(new DeliveryCancelledEvent(Id, CustomerId, itemsDto));
    }

    /// <summary>
    /// Oznacza dostawę jako zakończoną.
    /// </summary>
    public void Complete()
    {
        if (Status != DeliveryStatus.Registered)
            throw new InvalidFormatException(nameof(Status), "Zakończenie możliwe tylko dla dostaw ze statusem Zarejestrowana.");

        Status = DeliveryStatus.Completed;
    }

    /// <summary>
    /// Przywraca dostawę po anulowaniu (odwraca skutki anulowania konsumentami).
    /// </summary>
    public void Restore()
    {
        if (Status != DeliveryStatus.Cancelled)
            throw new InvalidFormatException(nameof(Status), "Przywrócenie możliwe tylko dla dostaw ze statusem Anulowana.");

        Status = DeliveryStatus.Registered;
        var itemsDto = _items.Select(i => new DeliveryItemDto(i.MaterialId, i.Quantity)).ToList();
        AddEvent(new DeliveryCreatedEvent(Id, CustomerId, DeliveryDate, itemsDto));
    }
}
