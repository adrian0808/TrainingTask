using Common.Infrastructure.Configuration;
using Customers.Domain.Models;
using Customers.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Customers.Infrastructure.Persistence;

/// <summary>
/// Kontekst bazy danych dla modułu Customers.
/// </summary>
public sealed class CustomersDbContext : DbContext
{
    /// <summary>
    /// Konstruktor bezparametrowy wymagany przez EF Core.
    /// </summary>
    public CustomersDbContext()
    {
    }

    /// <summary>
    /// Konstruktor z opcjami konfiguracji DbContext.
    /// </summary>
    /// <param name="options">Opcje konfiguracji DbContext.</param>
    public CustomersDbContext(DbContextOptions<CustomersDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Zbiór klientów.
    /// </summary>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>
    /// Tabela Outbox — wiadomości do wysłania do RabbitMQ (w tej samej transakcji co zmiany w klientach).
    /// </summary>
    public DbSet<CustomerOutboxMessage> OutboxMessages => Set<CustomerOutboxMessage>();

    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = AppSettingsConnectionString.TryGetDefaultConnection()
                ?? throw new InvalidOperationException(
                    "Brak ConnectionStrings:DefaultConnection. Ustaw wpis w appsettings.json hosta lub zmienną ConnectionStrings__DefaultConnection.");
            optionsBuilder.UseNpgsql(
                connectionString,
                npgsql => npgsql.MigrationsHistoryTable("__CustomersMigrationsHistory"));
        }
    }

    /// <summary>
    /// Konfiguruje model danych przy użyciu Fluent API.
    /// </summary>
    /// <param name="modelBuilder">Builder modelu.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(CustomersDbSchema.Module);
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomersDbContext).Assembly);
    }
}
