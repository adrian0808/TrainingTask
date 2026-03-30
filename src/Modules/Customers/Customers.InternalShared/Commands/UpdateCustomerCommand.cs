using Common.Application.Cqrs;

namespace Customers.InternalShared.Commands;

/// <summary>
/// Komenda aktualizacji danych klienta.
/// </summary>
/// <param name="Id">Identyfikator klienta do aktualizacji.</param>
/// <param name="FirstName">Imię.</param>
/// <param name="LastName">Nazwisko.</param>
/// <param name="PhoneNumber">Numer telefonu.</param>
/// <param name="Street">Ulica i numer (adres).</param>
/// <param name="City">Miasto.</param>
/// <param name="PostalCode">Kod pocztowy.</param>
/// <param name="Email">Adres e-mail.</param>
public record UpdateCustomerCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Street,
    string City,
    string PostalCode,
    string Email) : ICommand;
