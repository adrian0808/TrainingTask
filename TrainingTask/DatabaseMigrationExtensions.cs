using Customers.Infrastructure.Persistence;
using Deliveries.Infrastructure.Persistence;
using Materials.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace TrainingTask;

/// <summary>
/// Stosowanie migracji EF Core przy starcie hosta (tylko wybrane środowiska).
/// </summary>
public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Wykonuje <see cref="DatabaseFacade.MigrateAsync"/> dla kontekstów modułowych,
    /// gdy środowisko to Development lub Docker.
    /// </summary>
    public static async Task ApplyPendingMigrationsInDevelopmentAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment() && app.Environment.EnvironmentName != "Docker")
            return;

        var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger("DatabaseMigration");

        using var scope = app.Services.CreateScope();
        var sp = scope.ServiceProvider;

        async Task MigrateAsync<T>() where T : DbContext
        {
            try
            {
                var db = sp.GetRequiredService<T>();
                await db.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex,
                    "Nie udało się zastosować migracji dla {DbContext}. Upewnij się, że PostgreSQL działa.",
                    typeof(T).Name);
            }
        }

        await MigrateAsync<CustomersDbContext>();
        await MigrateAsync<DeliveriesDbContext>();
        await MigrateAsync<MaterialsDbContext>();
    }
}
