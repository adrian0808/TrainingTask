using Common.Domain.Entities;
using Common.Domain.Exceptions;
using Materials.Domain.Enums;
using Materials.Domain.ValueObjects;
using Materials.InternalShared.Events;

namespace Materials.Domain.Models;

/// <summary>
/// Korzeń agregatu surowca. Reprezentuje typ materiału w katalogu punktu skupu.
/// </summary>
public class Material : AggregateRoot
{
    /// <summary>Nazwa surowca.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Unikalny kod surowca (identyfikator biznesowy).</summary>
    public MaterialCode Code { get; private set; } = null!;

    /// <summary>Jednostka miary.</summary>
    public UnitOfMeasure Unit { get; private set; }

    /// <summary>Czy surowiec jest aktywny (dostępny do wyboru przy dostawach).</summary>
    public bool IsActive { get; private set; }

    /// <summary>Łączna ilość przyjęta w dostawach (aktualny status rynku).</summary>
    public decimal TotalQuantityReceived { get; private set; }

    private Material() { }

    /// <summary>
    /// Tworzy nowy surowiec z podanymi danymi.
    /// </summary>
    /// <param name="id">Unikalny identyfikator surowca.</param>
    /// <param name="name">Nazwa surowca (nie może być pusta).</param>
    /// <param name="code">Kod surowca (unikalny w systemie).</param>
    /// <param name="unit">Jednostka miary (enum).</param>
    /// <param name="isActive">Czy surowiec jest aktywny (domyślnie true).</param>
    public Material(Guid id, string name, MaterialCode code, UnitOfMeasure unit, bool isActive = true)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new EmptyValueException(nameof(name), "Nazwa surowca nie może być pusta.");

        Name = name.Trim();
        Code = code;
        Unit = unit;
        IsActive = isActive;

        AddEvent(new MaterialCreatedEvent(Id, Name, Code.Value, Unit.ToString(), IsActive));
    }

    /// <summary>
    /// Aktualizuje nazwę, jednostkę oraz flagę aktywności. Kod pozostaje niezmienny.
    /// </summary>
    /// <param name="name">Nowa nazwa (nie może być pusta).</param>
    /// <param name="unit">Nowa jednostka miary.</param>
    /// <param name="isActive">Czy surowiec ma być aktywny.</param>
    public void Update(string name, UnitOfMeasure unit, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new EmptyValueException(nameof(name), "Nazwa surowca nie może być pusta.");

        Name = name.Trim();
        Unit = unit;
        IsActive = isActive;

        AddEvent(new MaterialUpdatedEvent(Id, Name, Unit.ToString(), IsActive));
    }

    /// <summary>
    /// Reaguje na utworzenie dostawy – dodaje ilość do łącznej przyjętej (aktualny status rynku).
    /// </summary>
    /// <param name="quantity">Ilość do dodania.</param>
    public void AddReceivedQuantity(decimal quantity)
    {
        if (quantity <= 0)
            throw new InvalidFormatException(nameof(quantity), "Ilość musi być większa od zera.");
        TotalQuantityReceived += quantity;
    }

    /// <summary>
    /// Reaguje na anulowanie dostawy – korekta łącznej ilości przyjętej.
    /// </summary>
    /// <param name="quantity">Ilość do odjęcia.</param>
    public void SubtractReceivedQuantity(decimal quantity)
    {
        if (quantity <= 0)
            throw new InvalidFormatException(nameof(quantity), "Ilość musi być większa od zera.");
        if (TotalQuantityReceived < quantity)
            TotalQuantityReceived = 0;
        else
            TotalQuantityReceived -= quantity;
    }

    /// <summary>
    /// Oznacza surowiec jako nieaktywny (soft delete). Nieaktywne surowce nie są oferowane przy nowych dostawach.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        AddEvent(new MaterialDeactivatedEvent(Id, Code.Value));
    }
}
