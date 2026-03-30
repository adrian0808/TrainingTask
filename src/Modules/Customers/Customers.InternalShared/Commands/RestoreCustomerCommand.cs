using Common.Application.Cqrs;

namespace Customers.InternalShared.Commands;

/// <summary>
/// Komenda przywrócenia klienta po soft delete.
/// </summary>
/// <param name="Id">Identyfikator klienta.</param>
public record RestoreCustomerCommand(Guid Id) : ICommand;
