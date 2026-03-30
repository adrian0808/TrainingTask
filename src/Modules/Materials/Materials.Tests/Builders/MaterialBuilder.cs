using Materials.Domain;
using Materials.Domain.Enums;
using Materials.Domain.Models;
using Materials.Domain.ValueObjects;

namespace Materials.Tests.Builders;

/// <summary>
/// Builder do tworzenia instancji <see cref="Material"/> w testach jednostkowych (wzorzec Test Data Builder).
/// </summary>
public class MaterialBuilder
{
    private Guid _id;
    private string _name;
    private MaterialCode _code;
    private UnitOfMeasure _unit;
    private bool _isActive;

    private MaterialBuilder()
    {
        _id = Guid.NewGuid();
        _name = "Miedź";
        _code = new MaterialCode("CU-001");
        _unit = UnitOfMeasure.Kg;
        _isActive = true;
    }

    /// <summary>
    /// Punkt wejścia do budowania surowca z domyślnymi poprawnymi danymi.
    /// </summary>
    public static MaterialBuilder Given() => new();

    public MaterialBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public MaterialBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public MaterialBuilder WithCode(string code)
    {
        _code = new MaterialCode(code);
        return this;
    }

    public MaterialBuilder WithUnit(UnitOfMeasure unit)
    {
        _unit = unit;
        return this;
    }

    public MaterialBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public Material Build() => new Material(_id, _name, _code, _unit, _isActive);
}
