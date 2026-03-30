using Common.Application.Cqrs;
using Customers.Shared.Dtos;

namespace Customers.InternalShared.Queries;

/// <summary>
/// Zapytanie pobierające klienta po identyfikatorze.
/// </summary>
/// <param name="Id">Identyfikator klienta.</param>
public record GetCustomerByIdQuery(Guid Id) : IQuery<CustomerDto?>;
