using Common.Application.Cqrs;
using Customers.Shared.Dtos;

namespace Customers.InternalShared.Queries;

/// <summary>
/// Zapytanie pobierające wszystkich klientów.
/// </summary>
public record GetAllCustomersQuery(bool IncludeHidden = false) : IQuery<IReadOnlyList<CustomerDto>>;
