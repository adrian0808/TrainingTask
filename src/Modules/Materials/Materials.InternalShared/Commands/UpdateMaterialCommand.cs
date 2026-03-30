using Common.Application.Cqrs;

namespace Materials.InternalShared.Commands;

/// <summary>
/// Komenda aktualizacji danych surowca. Kod surowca pozostaje niezmienny.
/// </summary>
/// <param name="Id">Identyfikator surowca do aktualizacji.</param>
/// <param name="Name">Nazwa surowca.</param>
/// <param name="Unit">Jednostka miary: Kg, Ton, Szt, M3, Litr, M2.</param>
/// <param name="IsActive">Czy surowiec ma być aktywny.</param>
public record UpdateMaterialCommand(
    Guid Id,
    string Name,
    string Unit,
    bool IsActive) : ICommand;
