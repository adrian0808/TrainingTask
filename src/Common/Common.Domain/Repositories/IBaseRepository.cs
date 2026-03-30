using Common.Domain.Entities;

namespace Common.Domain.Repositories;

/// <summary>
/// Bazowy kontrakt persystencji agregatów. Implementacja w Infrastructure dla każdego agregatu.
/// </summary>
/// <typeparam name="TAggregate">Typ korzenia agregatu.</typeparam>
public interface IBaseRepository<TAggregate> where TAggregate : AggregateRoot
{
    /// <summary>
    /// Pobiera agregat po identyfikatorze lub null, gdy nie znaleziono.
    /// </summary>
    /// <param name="id">Identyfikator agregatu.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <returns>Agregat, jeśli znaleziono; w przeciwnym razie null.</returns>
    Task<TAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pobiera wszystkie agregaty danego typu.
    /// </summary>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <returns>Lista agregatów (może być pusta).</returns>
    Task<IReadOnlyList<TAggregate>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Zapisuje nowy agregat.
    /// </summary>
    /// <param name="aggregate">Agregat do dodania.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    Task AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Usuwa agregat o podanym identyfikatorze.
    /// </summary>
    /// <param name="id">Identyfikator agregatu do usunięcia.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Zapisuje oczekujące zmiany do bazy (np. wywołanie SaveChanges).
    /// </summary>
    /// <param name="cancellationToken">Token anulowania.</param>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
