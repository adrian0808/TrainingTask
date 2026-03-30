using Common.Infrastructure.Configuration;
using Materials.Domain.Repositories;
using Materials.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Materials.Infrastructure.DependencyInjection;

/// <summary>
/// Rejestracja usług modułu Materials w kontenerze DI.
/// </summary>
public static class DI
{
    /// <summary>
    /// Konfiguruje usługi infrastruktury modułu Materials (DbContext i IMaterialRepository).
    /// </summary>
    public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? AppSettingsConnectionString.TryGetDefaultConnection()
            ?? throw new InvalidOperationException(
                "Brak ConnectionStrings:DefaultConnection. Ustaw wpis w appsettings.json hosta lub zmienną ConnectionStrings__DefaultConnection.");

        services.AddDbContext<MaterialsDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__MaterialsMigrationsHistory"));
            options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        });

        services.AddScoped<IMaterialRepository, MaterialRepository>();
    }
}
