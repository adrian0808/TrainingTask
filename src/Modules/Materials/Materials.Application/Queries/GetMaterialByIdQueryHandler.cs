using Common.Application.Cqrs;
using Materials.Domain.Repositories;
using Materials.InternalShared.Queries;
using Materials.Shared.Dtos;
using Mapster;

namespace Materials.Application.Queries;

/// <summary>
/// Handler zapytania pobierającego surowiec po identyfikatorze.
/// </summary>
public sealed class GetMaterialByIdQueryHandler : IQueryHandler<GetMaterialByIdQuery, MaterialDto?>
{
    private readonly IMaterialRepository _repository;

    public GetMaterialByIdQueryHandler(IMaterialRepository repository)
    {
        _repository = repository;
    }

    public async Task<MaterialDto?> Handle(
        GetMaterialByIdQuery request,
        CancellationToken cancellationToken)
    {
        var material = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return material?.Adapt<MaterialDto>();
    }
}
