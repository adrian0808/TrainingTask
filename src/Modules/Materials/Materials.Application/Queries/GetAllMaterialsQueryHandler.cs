using Common.Application.Cqrs;
using Materials.Domain.Repositories;
using Materials.InternalShared.Queries;
using Materials.Shared.Dtos;
using Mapster;

namespace Materials.Application.Queries;

/// <summary>
/// Handler zapytania pobierającego listę surowców.
/// </summary>
public sealed class GetAllMaterialsQueryHandler : IQueryHandler<GetAllMaterialsQuery, IReadOnlyList<MaterialDto>>
{
    private readonly IMaterialRepository _repository;

    public GetAllMaterialsQueryHandler(IMaterialRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<MaterialDto>> Handle(
        GetAllMaterialsQuery request,
        CancellationToken cancellationToken)
    {
        var materials = await _repository.GetAllAsync(cancellationToken);
        var list = materials.Adapt<List<MaterialDto>>();

        if (request.ActiveOnly)
            return list.Where(m => m.IsActive).ToList();

        return list;
    }
}
