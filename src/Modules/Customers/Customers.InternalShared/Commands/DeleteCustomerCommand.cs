using Common.Application.Cqrs;

namespace Customers.InternalShared.Commands;

/// <summary>
/// Komenda usunięcia klienta.
/// </summary>
/// <param name="Id">Identyfikator klienta do usunięcia.</param>
public record DeleteCustomerCommand(Guid Id) : ICommand;
