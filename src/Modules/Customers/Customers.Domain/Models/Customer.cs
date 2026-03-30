using Common.Domain.Entities;
using Common.Domain.Exceptions;
using Customers.InternalShared.Events;
using Customers.Domain.ValueObjects;

namespace Customers.Domain.Models;

/// <summary>
/// Korzeń agregatu klienta punktu skupu. Przechowuje dane identyfikacyjne i kontaktowe.
/// </summary>
public class Customer : AggregateRoot
{
    /// <summary>Imię klienta.</summary>
    public string FirstName { get; private set; } = string.Empty;

    /// <summary>Nazwisko klienta.</summary>
    public string LastName { get; private set; } = string.Empty;

    /// <summary>Numer PESEL (polski identyfikator).</summary>
    public Pesel Pesel { get; private set; } = null!;

    /// <summary>Numer telefonu kontaktowego.</summary>
    public PhoneNumber PhoneNumber { get; private set; } = null!;

    /// <summary>Adres zamieszkania.</summary>
    public Address Address { get; private set; } = null!;

    /// <summary>Adres e-mail.</summary>
    public Email Email { get; private set; } = null!;

    /// <summary>Liczba zarejestrowanych dostaw (aktualny status klienta).</summary>
    public int DeliveryCount { get; private set; }
    public bool IsDeleted { get; private set; }

    private Customer() { }

    /// <summary>
    /// Tworzy nowego klienta z podanymi danymi.
    /// </summary>
    /// <param name="id">Unikalny identyfikator klienta.</param>
    /// <param name="firstName">Imię (nie może być puste).</param>
    /// <param name="lastName">Nazwisko (nie może być puste).</param>
    /// <param name="pesel">PESEL (zwalidowany).</param>
    /// <param name="phoneNumber">Numer telefonu.</param>
    /// <param name="address">Adres zamieszkania.</param>
    /// <param name="email">Adres e-mail.</param>
    public Customer(
        Guid id,
        string firstName,
        string lastName,
        Pesel pesel,
        PhoneNumber phoneNumber,
        Address address,
        Email email)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new EmptyValueException(nameof(firstName), "First name cannot be empty.");
        if (string.IsNullOrWhiteSpace(lastName))
            throw new EmptyValueException(nameof(lastName), "Last name cannot be empty.");

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Pesel = pesel;
        PhoneNumber = phoneNumber;
        Address = address;
        Email = email;

        // Publikuj event domenowy - klient został poprawnie utworzony
        AddEvent(new CustomerCreatedEvent(
            Id,
            FirstName,
            LastName,
            Email.Value,
            Address.Street,
            Address.City,
            Address.PostalCode
        ));
    }

    /// <summary>
    /// Zmienia imię i nazwisko klienta.
    /// </summary>
    /// <param name="firstName">Nowe imię (nie może być puste).</param>
    /// <param name="lastName">Nowe nazwisko (nie może być puste).</param>
    public void Rename(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new EmptyValueException(nameof(firstName), "First name cannot be empty.");
        if (string.IsNullOrWhiteSpace(lastName))
            throw new EmptyValueException(nameof(lastName), "Last name cannot be empty.");
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
    }

    /// <summary>
    /// Aktualizuje numer telefonu klienta.
    /// </summary>
    /// <param name="phoneNumber">Nowy numer telefonu.</param>
    public void UpdatePhoneNumber(PhoneNumber phoneNumber) => PhoneNumber = phoneNumber;

    /// <summary>
    /// Aktualizuje adres e-mail klienta.
    /// </summary>
    /// <param name="email">Nowy adres e-mail.</param>
    public void UpdateEmail(Email email) => Email = email;

    /// <summary>
    /// Aktualizuje adres zamieszkania klienta.
    /// </summary>
    /// <param name="address">Nowy adres.</param>
    public void UpdateAddress(Address address)
    {
        var oldAddress = Address;
        Address = address;

        // Publikuj event domenowy - adres został zmieniony
        AddEvent(new CustomerAddressChangedEvent(
            Id,
            oldAddress.Street,
            oldAddress.City,
            oldAddress.PostalCode,
            address.Street,
            address.City,
            address.PostalCode
        ));
    }

    /// <summary>
    /// Reaguje na utworzenie dostawy – inkrementuje licznik dostaw (aktualny status klienta).
    /// </summary>
    public void RecordDeliveryCreated()
    {
        DeliveryCount++;
    }

    /// <summary>
    /// Reaguje na anulowanie dostawy – korekta licznika dostaw.
    /// </summary>
    public void RecordDeliveryCancelled()
    {
        if (DeliveryCount > 0)
            DeliveryCount--;
    }

    /// <summary>
    /// Oznacza klienta jako usuniętego i publikuje odpowiedni event domenowy.
    /// </summary>
    public void MarkAsDeleted()
    {
        if (IsDeleted)
            return;

        IsDeleted = true;
        // Publikuj event domenowy - klient został oznaczony do usunięcia
        AddEvent(new CustomerDeletedEvent(Id));
    }

    public void Restore()
    {
        IsDeleted = false;
    }
}
