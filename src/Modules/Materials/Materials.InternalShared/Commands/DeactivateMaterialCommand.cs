using Common.Application.Cqrs;

namespace Materials.InternalShared.Commands;

/// <summary>
/// Komenda dezaktywacji surowca (soft delete). Ustawia IsActive = false.
/// </summary>
/// <param name="Id">Identyfikator surowca do dezaktywacji.</param>
public record DeactivateMaterialCommand(Guid Id) : ICommand;
