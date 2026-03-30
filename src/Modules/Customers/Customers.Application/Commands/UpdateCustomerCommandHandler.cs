using Common.Application.Cqrs;
using Common.Domain.Exceptions;
using Customers.Application.Exceptions;
using Customers.Domain.Repositories;
using Customers.Domain.ValueObjects;
using Customers.InternalShared.Commands;

namespace Customers.Application.Commands;

/// <summary>
/// Handler komendy aktualizacji klienta. Sprawdza istnienie klienta, waliduje unikalność e-mail (jeśli zmieniony) i aktualizuje dane.
/// </summary>
public sealed class UpdateCustomerCommandHandler : ICommandHandler<UpdateCustomerCommand>
{
    private readonly ICustomerRepository _repository;

    /// <summary>
    /// Inicjalizuje handler z repozytorium klientów.
    /// </summary>
    /// <param name="repository">Repozytorium klientów.</param>
    public UpdateCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Wykonuje komendę: znajduje klienta, waliduje unikalność e-mail (jeśli zmieniony) i aktualizuje dane.
    /// </summary>
    /// <param name="request">Komenda z danymi do aktualizacji.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <exception cref="EmptyValueException">Gdy imię lub nazwisko jest puste.</exception>
    /// <exception cref="EntityNotFoundException{Customer}">Gdy klient nie został znaleziony.</exception>
    /// <exception cref="CustomerDuplicateEmailException">Gdy klient o podanym e-mail już istnieje (jeśli e-mail został zmieniony).</exception>
    public async Task Handle(
        UpdateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (customer is null)
            throw new EntityNotFoundException<Customers.Domain.Models.Customer>(request.Id);

        var email = new Email(request.Email);

        // Sprawdź unikalność e-mail tylko jeśli został zmieniony
        if (customer.Email.Value != email.Value)
        {
            var existingByEmail = await _repository.GetByEmailAsync(email, cancellationToken);
            if (existingByEmail is not null && existingByEmail.Id != request.Id)
                throw new CustomerDuplicateEmailException();
        }

        var phoneNumber = new PhoneNumber(request.PhoneNumber);
        var address = new Address(request.Street, request.City, request.PostalCode);

        customer.Rename(request.FirstName, request.LastName);
        customer.UpdatePhoneNumber(phoneNumber);
        customer.UpdateEmail(email);
        customer.UpdateAddress(address);

        await _repository.SaveChangesAsync(cancellationToken);
    }
}
