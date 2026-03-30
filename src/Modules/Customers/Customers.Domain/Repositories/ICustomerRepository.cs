using Common.Domain.Repositories;
using Customers.Domain.Models;
using Customers.Domain.ValueObjects;

namespace Customers.Domain.Repositories;

/// <summary>
/// Repozytorium agregatu Customer. Dziedziczy pełny kontrakt IBaseRepository (pobieranie, dodawanie, usuwanie, zapis).
/// Udostępnia także wyszukiwanie po PESEL i e-mail w celu walidacji unikalności.
/// </summary>
public interface ICustomerRepository : IBaseRepository<Customer>
{
    /// <summary>
    /// Pobiera klientów. Gdy <paramref name="includeDeleted"/> jest false, pomija rekordy ze soft delete (filtrowanie po stronie EF).
    /// </summary>
    Task<IReadOnlyList<Customer>> GetAllAsync(bool includeDeleted, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pobiera klienta po numerze PESEL lub null, gdy nie znaleziono.
    /// </summary>
    /// <param name="pesel">Numer PESEL.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <returns>Klient, jeśli znaleziono; w przeciwnym razie null.</returns>
    Task<Customer?> GetByPeselAsync(Pesel pesel, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pobiera klienta po adresie e-mail lub null, gdy nie znaleziono.
    /// </summary>
    /// <param name="email">Adres e-mail.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <returns>Klient, jeśli znaleziono; w przeciwnym razie null.</returns>
    Task<Customer?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);
}
