using Common.Infrastructure.Configuration;
using Deliveries.Domain.Models;
using Deliveries.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Deliveries.Infrastructure.Persistence;

/// <summary>
/// Kontekst bazy danych dla modułu Deliveries.
/// </summary>
public sealed class DeliveriesDbContext : DbContext
{
    /// <summary>
    /// Konstruktor bezparametrowy wymagany przez EF Core (migracje, design-time).
    /// </summary>
    public DeliveriesDbContext()
    {
    }

    /// <summary>
    /// Konstruktor z opcjami konfiguracji DbContext.
    /// </summary>
    public DeliveriesDbContext(DbContextOptions<DeliveriesDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Zbiór dostaw.
    /// </summary>
    public DbSet<Delivery> Deliveries => Set<Delivery>();

    /// <summary>
    /// Tabela Outbox modułu Deliveries – wiadomości do wysłania do RabbitMQ (w tej samej transakcji co zmiany domenowe).
    /// </summary>
    public DbSet<DeliveryOutboxMessage> OutboxMessages => Set<DeliveryOutboxMessage>();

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
        modelBuilder.HasDefaultSchema(DeliveriesDbSchema.Module);
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeliveriesDbContext).Assembly);
    }
}
