using Common.Application.Cqrs;

namespace Customers.InternalShared.Commands;

/// <summary>
/// Komenda tworzenia nowego klienta.
/// </summary>
/// <param name="FirstName">Imię.</param>
/// <param name="LastName">Nazwisko.</param>
/// <param name="Pesel">Numer PESEL (11 cyfr).</param>
/// <param name="PhoneNumber">Numer telefonu.</param>
/// <param name="Street">Ulica i numer (adres).</param>
/// <param name="City">Miasto.</param>
/// <param name="PostalCode">Kod pocztowy.</param>
/// <param name="Email">Adres e-mail.</param>
public record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string Pesel,
    string PhoneNumber,
    string Street,
    string City,
    string PostalCode,
    string Email) : ICommand<Guid>;
