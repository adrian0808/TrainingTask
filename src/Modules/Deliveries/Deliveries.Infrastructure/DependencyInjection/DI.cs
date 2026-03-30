using Common.Infrastructure.Configuration;
using Deliveries.Domain.Repositories;
using Deliveries.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Deliveries.Infrastructure.DependencyInjection;

/// <summary>
/// Rejestracja usług modułu Deliveries w kontenerze DI.
/// </summary>
public static class DI
{
    /// <summary>
    /// Konfiguruje usługi infrastruktury modułu Deliveries (DbContext i IDeliveryRepository).
    /// </summary>
    public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? AppSettingsConnectionString.TryGetDefaultConnection()
            ?? throw new InvalidOperationException(
                "Brak ConnectionStrings:DefaultConnection. Ustaw wpis w appsettings.json hosta lub zmienną ConnectionStrings__DefaultConnection.");

        services.AddDbContext<DeliveriesDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__DeliveriesMigrationsHistory")));

        services.AddScoped<IDeliveryRepository, DeliveryRepository>();
    }
}
