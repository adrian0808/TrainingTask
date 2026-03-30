using Common.Application.Cqrs;
using Common.Domain.Exceptions;
using Customers.Domain.Models;
using Customers.Domain.Repositories;
using Customers.InternalShared.Commands;

namespace Customers.Application.Commands;

/// <summary>
/// Handler komendy przywrócenia klienta po soft delete.
/// </summary>
public sealed class RestoreCustomerCommandHandler : ICommandHandler<RestoreCustomerCommand>
{
    private readonly ICustomerRepository _repository;

    public RestoreCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    /// <exception cref="EntityNotFoundException{Customer}">Gdy klient nie został znaleziony.</exception>
    public async Task Handle(
        RestoreCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (customer is null)
            throw new EntityNotFoundException<Customer>(request.Id);

        customer.Restore();
        await _repository.SaveChangesAsync(cancellationToken);
    }
}
