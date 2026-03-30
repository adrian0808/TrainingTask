using Common.Infrastructure.Configuration;
using Customers.Domain.Repositories;
using Customers.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Customers.Infrastructure.DependencyInjection;

/// <summary>
/// Rejestracja usług modułu Customers w kontenerze DI.
/// </summary>
public static class DI
{
    /// <summary>
    /// Konfiguruje usługi infrastruktury modułu Customers (m.in. <see cref="ICustomerRepository"/> i <see cref="CustomersDbContext"/>).
    /// Connection string: <c>ConnectionStrings:DefaultConnection</c> w <c>appsettings.json</c> hosta (lub zmienna środowiskowa).
    /// </summary>
    public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? AppSettingsConnectionString.TryGetDefaultConnection()
            ?? throw new InvalidOperationException(
                "Brak ConnectionStrings:DefaultConnection. Ustaw wpis w appsettings.json hosta lub zmienną ConnectionStrings__DefaultConnection.");

        services.AddDbContext<CustomersDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__CustomersMigrationsHistory"));
            options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        });

        services.AddScoped<ICustomerRepository, CustomerRepository>();
    }
}
