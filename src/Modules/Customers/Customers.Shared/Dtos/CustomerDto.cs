namespace Customers.Shared.Dtos;

/// <summary>
/// DTO reprezentujące dane klienta do zwrócenia przez API.
/// </summary>
/// <param name="Id">Identyfikator klienta.</param>
/// <param name="FirstName">Imię.</param>
/// <param name="LastName">Nazwisko.</param>
/// <param name="Pesel">Numer PESEL.</param>
/// <param name="PhoneNumber">Numer telefonu.</param>
/// <param name="Street">Ulica i numer (adres).</param>
/// <param name="City">Miasto.</param>
/// <param name="PostalCode">Kod pocztowy.</param>
/// <param name="Email">Adres e-mail.</param>
/// <param name="DeliveryCount">Liczba zarejestrowanych dostaw (aktualny status klienta).</param>
/// <param name="IsDeleted">Czy klient jest ukryty (soft delete).</param>
public record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Pesel,
    string PhoneNumber,
    string Street,
    string City,
    string PostalCode,
    string Email,
    int DeliveryCount,
    bool IsDeleted);
