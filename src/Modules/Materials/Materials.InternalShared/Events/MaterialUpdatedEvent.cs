using Common.Domain.Events;

namespace Materials.InternalShared.Events;

/// <summary>
/// Event: dane surowca zostały zaktualizowane.
/// </summary>
/// <param name="MaterialId">Identyfikator surowca.</param>
/// <param name="Name">Nowa nazwa surowca.</param>
/// <param name="Unit">Nowa jednostka miary.</param>
/// <param name="IsActive">Czy surowiec jest aktywny.</param>
public record MaterialUpdatedEvent(
    Guid MaterialId,
    string Name,
    string Unit,
    bool IsActive
) : EventBase;
