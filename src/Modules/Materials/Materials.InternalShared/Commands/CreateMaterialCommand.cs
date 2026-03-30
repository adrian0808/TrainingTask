using Common.Application.Cqrs;

namespace Materials.InternalShared.Commands;

/// <summary>
/// Komenda tworzenia nowego surowca.
/// </summary>
/// <param name="Name">Nazwa surowca.</param>
/// <param name="Code">Kod surowca (unikalny w systemie).</param>
/// <param name="Unit">Jednostka miary: Kg, Ton, Szt, M3, Litr, M2.</param>
public record CreateMaterialCommand(
    string Name,
    string Code,
    string Unit) : ICommand<Guid>;
