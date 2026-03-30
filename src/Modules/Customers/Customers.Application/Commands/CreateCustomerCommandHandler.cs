using Common.Application.Cqrs;
using Customers.Application.Exceptions;
using Customers.Domain.Models;
using Customers.Domain.Repositories;
using Customers.Domain.ValueObjects;
using Customers.InternalShared.Commands;

namespace Customers.Application.Commands;

/// <summary>
/// Handler komendy tworzenia klienta. Sprawdza unikalność PESEL i e-mail, tworzy agregat i zapisuje.
/// </summary>
public sealed class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _repository;

    /// <summary>
    /// Inicjalizuje handler z repozytorium klientów.
    /// </summary>
    /// <param name="repository">Repozytorium klientów.</param>
    public CreateCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Wykonuje komendę: waliduje unikalność PESEL i e-mail, tworzy klienta i zapisuje do bazy.
    /// </summary>
    /// <param name="request">Komenda z danymi klienta.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <returns>Identyfikator utworzonego klienta.</returns>
    /// <exception cref="CustomerDuplicatePeselException">Gdy klient o podanym PESEL już istnieje.</exception>
    /// <exception cref="CustomerDuplicateEmailException">Gdy klient o podanym e-mail już istnieje.</exception>
    public async Task<Guid> Handle(
        CreateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var pesel = new Pesel(request.Pesel);
        var email = new Email(request.Email);

        var existingByPesel = await _repository.GetByPeselAsync(pesel, cancellationToken);
        if (existingByPesel is not null)
            throw new CustomerDuplicatePeselException();

        var existingByEmail = await _repository.GetByEmailAsync(email, cancellationToken);
        if (existingByEmail is not null)
            throw new CustomerDuplicateEmailException();

        var phoneNumber = new PhoneNumber(request.PhoneNumber);
        var address = new Address(request.Street, request.City, request.PostalCode);

        var id = Guid.NewGuid();
        var customer = new Customer(
            id,
            request.FirstName,
            request.LastName,
            pesel,
            phoneNumber,
            address,
            email);

        await _repository.AddAsync(customer, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return id;
    }
}
