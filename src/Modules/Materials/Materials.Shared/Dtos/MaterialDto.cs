namespace Materials.Shared.Dtos;

/// <summary>
/// DTO reprezentujące dane surowca do zwrócenia przez API.
/// </summary>
/// <param name="Id">Identyfikator surowca.</param>
/// <param name="Name">Nazwa surowca.</param>
/// <param name="Code">Kod surowca.</param>
/// <param name="Unit">Jednostka miary.</param>
/// <param name="IsActive">Czy surowiec jest aktywny.</param>
/// <param name="TotalQuantityReceived">Łączna ilość przyjęta w dostawach (aktualny status rynku).</param>
public record MaterialDto(
    Guid Id,
    string Name,
    string Code,
    string Unit,
    bool IsActive,
    decimal TotalQuantityReceived);
