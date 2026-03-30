using Common.Domain.Events;

namespace Customers.InternalShared.Events;

/// <summary>
/// Event: klient został utworzony.
/// </summary>
/// <param name="CustomerId">Identyfikator utworzonego klienta.</param>
/// <param name="FirstName">Imię klienta.</param>
/// <param name="LastName">Nazwisko klienta.</param>
/// <param name="Email">Adres e-mail klienta.</param>
/// <param name="Street">Ulica i numer (adres).</param>
/// <param name="City">Miasto.</param>
/// <param name="PostalCode">Kod pocztowy.</param>
public record CustomerCreatedEvent(
    Guid CustomerId,
    string FirstName,
    string LastName,
    string Email,
    string Street,
    string City,
    string PostalCode
) : EventBase;
