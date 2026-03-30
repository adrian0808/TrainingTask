using Common.Application.Cqrs;
using Common.Domain.Exceptions;
using Customers.Domain.Models;
using Customers.Domain.Repositories;
using Customers.InternalShared.Commands;

namespace Customers.Application.Commands;

/// <summary>
/// Handler komendy usunięcia klienta. Sprawdza istnienie klienta i usuwa go z bazy.
/// </summary>
public sealed class DeleteCustomerCommandHandler : ICommandHandler<DeleteCustomerCommand>
{
    private readonly ICustomerRepository _repository;

    /// <summary>
    /// Inicjalizuje handler z repozytorium klientów.
    /// </summary>
    /// <param name="repository">Repozytorium klientów.</param>
    public DeleteCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Wykonuje komendę: znajduje klienta i usuwa go z bazy.
    /// </summary>
    /// <param name="request">Komenda z identyfikatorem klienta do usunięcia.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <exception cref="EntityNotFoundException{Customer}">Gdy klient nie został znaleziony.</exception>
    public async Task Handle(
        DeleteCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (customer is null)
            throw new EntityNotFoundException<Customer>(request.Id);

        // DeleteByIdAsync automatycznie oznacza klienta jako usuniętego (dodaje event)
        await _repository.DeleteByIdAsync(request.Id, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }
}
