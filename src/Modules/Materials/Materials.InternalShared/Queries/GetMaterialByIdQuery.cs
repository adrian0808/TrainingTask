using Common.Application.Cqrs;
using Materials.Shared.Dtos;

namespace Materials.InternalShared.Queries;

/// <summary>
/// Zapytanie pobierające surowiec po identyfikatorze.
/// </summary>
/// <param name="Id">Identyfikator surowca.</param>
public record GetMaterialByIdQuery(Guid Id) : IQuery<MaterialDto?>;
