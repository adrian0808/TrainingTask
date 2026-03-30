using Common.Application.Cqrs;

namespace Deliveries.InternalShared.Commands;

/// <summary>
/// Komenda anulowania dostawy (soft delete).
/// </summary>
/// <param name="Id">Identyfikator dostawy do anulowania.</param>
public record CancelDeliveryCommand(Guid Id) : ICommand;

/// <summary>
/// Komenda przywrócenia dostawy po anulowaniu.
/// </summary>
/// <param name="Id">Identyfikator dostawy do przywrócenia.</param>
public record RestoreDeliveryCommand(Guid Id) : ICommand;

/// <summary>
/// Komenda oznaczenia dostawy jako zakończona.
/// </summary>
/// <param name="Id">Identyfikator dostawy.</param>
public record CompleteDeliveryCommand(Guid Id) : ICommand;
