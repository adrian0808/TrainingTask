using Common.Domain.Events;

namespace Materials.InternalShared.Events;

/// <summary>
/// Event: surowiec został dezaktywowany (soft delete).
/// </summary>
/// <param name="MaterialId">Identyfikator dezaktywowanego surowca.</param>
/// <param name="Code">Kod surowca (identyfikator biznesowy).</param>
public record MaterialDeactivatedEvent(
    Guid MaterialId,
    string Code
) : EventBase;
