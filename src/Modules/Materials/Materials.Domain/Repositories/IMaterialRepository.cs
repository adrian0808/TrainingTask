using Common.Domain.Repositories;
using Materials.Domain.Models;
using Materials.Domain.ValueObjects;

namespace Materials.Domain.Repositories;

/// <summary>
/// Repozytorium agregatu Material. Udostępnia operacje CRUD oraz wyszukiwanie po kodzie (walidacja unikalności).
/// </summary>
public interface IMaterialRepository : IBaseRepository<Material>
{
    /// <summary>
    /// Pobiera surowiec po kodzie lub null, gdy nie znaleziono.
    /// </summary>
    /// <param name="code">Kod surowca.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <returns>Surowiec, jeśli znaleziono; w przeciwnym razie null.</returns>
    Task<Material?> GetByCodeAsync(MaterialCode code, CancellationToken cancellationToken = default);
}
