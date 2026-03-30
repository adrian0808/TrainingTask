using Common.Application.Cqrs;
using Materials.Shared.Dtos;

namespace Materials.InternalShared.Queries;

/// <summary>
/// Zapytanie pobierające listę surowców.
/// </summary>
/// <param name="ActiveOnly">Jeśli true, zwraca tylko surowce z IsActive = true (np. do list rozwijanych).</param>
public record GetAllMaterialsQuery(bool ActiveOnly = false) : IQuery<IReadOnlyList<MaterialDto>>;
