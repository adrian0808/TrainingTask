using Common.Application.Cqrs;
using Customers.Domain.Repositories;
using Customers.InternalShared.Queries;
using Customers.Shared.Dtos;
using Mapster;

namespace Customers.Application.Queries;

/// <summary>
/// Handler zapytania pobierającego klienta po identyfikatorze.
/// </summary>
public sealed class GetCustomerByIdQueryHandler : IQueryHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly ICustomerRepository _repository;

    /// <summary>
    /// Inicjalizuje handler z repozytorium klientów.
    /// </summary>
    /// <param name="repository">Repozytorium klientów.</param>
    public GetCustomerByIdQueryHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Wykonuje zapytanie: pobiera klienta po identyfikatorze i mapuje na DTO.
    /// </summary>
    /// <param name="request">Zapytanie z identyfikatorem klienta.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <returns>DTO klienta lub null, jeśli nie znaleziono.</returns>
    public async Task<CustomerDto?> Handle(
        GetCustomerByIdQuery request,
        CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (customer is null)
            return null;

        return customer.Adapt<CustomerDto>();
    }
}
