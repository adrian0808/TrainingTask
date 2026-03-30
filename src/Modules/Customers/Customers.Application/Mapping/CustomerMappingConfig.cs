using Customers.Domain.Models;
using Customers.Shared.Dtos;
using Mapster;

namespace Customers.Application.Mapping;

/// <summary>
/// Konfiguracja Mapster: Customer (domena) → CustomerDto.
/// </summary>
public sealed class CustomerMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Customer, CustomerDto>()
            .Map(d => d.Pesel, s => s.Pesel.Value)
            .Map(d => d.PhoneNumber, s => s.PhoneNumber.Value)
            .Map(d => d.Street, s => s.Address.Street)
            .Map(d => d.City, s => s.Address.City)
            .Map(d => d.PostalCode, s => s.Address.PostalCode)
            .Map(d => d.Email, s => s.Email.Value)
            .Map(d => d.IsDeleted, s => s.IsDeleted);
    }
}
