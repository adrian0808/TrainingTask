using Common.Infrastructure.Configuration;
using Materials.Domain.Models;
using Materials.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Materials.Infrastructure.Persistence;

/// <summary>
/// Kontekst bazy danych dla modułu Materials.
/// </summary>
public sealed class MaterialsDbContext : DbContext
{
    /// <summary>
    /// Konstruktor bezparametrowy wymagany przez EF Core (migracje, design-time).
    /// </summary>
    public MaterialsDbContext()
    {
    }

    /// <summary>
    /// Konstruktor z opcjami konfiguracji DbContext.
    /// </summary>
    /// <param name="options">Opcje konfiguracji DbContext.</param>
    public MaterialsDbContext(DbContextOptions<MaterialsDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Zbiór surowców.
    /// </summary>
    public DbSet<Material> Materials => Set<Material>();

    /// <summary>
    /// Tabela Outbox — wiadomości do wysłania do RabbitMQ (w tej samej transakcji co zmiany w surowcach).
    /// </summary>
    public DbSet<MaterialOutboxMessage> OutboxMessages => Set<MaterialOutboxMessage>();

    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = AppSettingsConnectionString.TryGetDefaultConnection()
                ?? throw new InvalidOperationException(
                    "Brak ConnectionStrings:DefaultConnection. Ustaw wpis w appsettings.json hosta lub zmienną ConnectionStrings__DefaultConnection.");
            optionsBuilder.UseNpgsql(connectionString);
        }
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(MaterialsDbSchema.Module);
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MaterialsDbContext).Assembly);
    }
}
