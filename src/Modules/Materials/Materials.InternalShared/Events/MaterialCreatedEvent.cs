using Common.Domain.Events;

namespace Materials.InternalShared.Events;

/// <summary>
/// Event: surowiec został utworzony.
/// </summary>
/// <param name="MaterialId">Identyfikator utworzonego surowca.</param>
/// <param name="Name">Nazwa surowca.</param>
/// <param name="Code">Kod surowca.</param>
/// <param name="Unit">Jednostka miary.</param>
/// <param name="IsActive">Czy surowiec jest aktywny.</param>
public record MaterialCreatedEvent(
    Guid MaterialId,
    string Name,
    string Code,
    string Unit,
    bool IsActive
) : EventBase;
