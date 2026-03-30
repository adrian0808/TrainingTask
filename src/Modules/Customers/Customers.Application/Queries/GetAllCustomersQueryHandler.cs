using Common.Application.Cqrs;
using Customers.Domain.Repositories;
using Customers.InternalShared.Queries;
using Customers.Shared.Dtos;
using Mapster;

namespace Customers.Application.Queries;

/// <summary>
/// Handler zapytania pobierającego wszystkich klientów.
/// </summary>
public sealed class GetAllCustomersQueryHandler : IQueryHandler<GetAllCustomersQuery, IReadOnlyList<CustomerDto>>
{
    private readonly ICustomerRepository _repository;

    /// <summary>
    /// Inicjalizuje handler z repozytorium klientów.
    /// </summary>
    /// <param name="repository">Repozytorium klientów.</param>
    public GetAllCustomersQueryHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Wykonuje zapytanie: pobiera wszystkich klientów i mapuje na DTO.
    /// </summary>
    /// <param name="request">Zapytanie.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    /// <returns>Lista DTO klientów.</returns>
    public async Task<IReadOnlyList<CustomerDto>> Handle(
        GetAllCustomersQuery request,
        CancellationToken cancellationToken)
    {
        var customers = await _repository.GetAllAsync(request.IncludeHidden, cancellationToken);

        return customers.Adapt<List<CustomerDto>>();
    }
}
