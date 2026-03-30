using Materials.Domain.Models;
using Materials.Shared.Dtos;
using Mapster;

namespace Materials.Application.Mapping;

/// <summary>
/// Konfiguracja Mapster: Material (domena) → MaterialDto.
/// </summary>
public sealed class MaterialMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Material, MaterialDto>()
            .Map(d => d.Code, s => s.Code.Value)
            .Map(d => d.Unit, s => s.Unit.ToString());
    }
}
