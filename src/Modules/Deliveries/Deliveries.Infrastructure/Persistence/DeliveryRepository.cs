using System.Text.Json;
using Deliveries.Domain.Models;
using Deliveries.Domain.Repositories;
using Deliveries.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Deliveries.Infrastructure.Persistence;

/// <summary>
/// Implementacja repozytorium dostaw z użyciem EF Core.
/// Eventy domenowe są zapisywane do Outbox w tej samej transakcji; wysyłka do RabbitMQ odbywa się przez Outbox processor.
/// </summary>
public sealed class DeliveryRepository : IDeliveryRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly DeliveriesDbContext _context;

    public DeliveryRepository(DeliveriesDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<Delivery?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Deliveries
            .Include(d => d.Items)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Delivery>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Deliveries
            .Include(d => d.Items)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddAsync(Delivery aggregate, CancellationToken cancellationToken = default)
    {
        await _context.Deliveries.AddAsync(aggregate, cancellationToken);
    }

    /// <inheritdoc />
    public Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Dla dostaw używamy Cancel() zamiast fizycznego usuwania
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = _context.ChangeTracker
            .Entries<Delivery>()
            .Where(e => e.Entity.Events.Any())
            .SelectMany(e => e.Entity.Events)
            .ToList();

        var now = DateTime.UtcNow;
        foreach (var domainEvent in domainEvents)
        {
            var eventType = domainEvent.GetType();
            var payload = JsonSerializer.Serialize(domainEvent, eventType, JsonOptions);
            _context.OutboxMessages.Add(new DeliveryOutboxMessage 
            {
                Id = Guid.NewGuid(),
                EventType = eventType.AssemblyQualifiedName ?? eventType.FullName ?? eventType.Name,
                Payload = payload,
                CreatedAt = now,
                ProcessedAt = null
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        foreach (var entry in _context.ChangeTracker.Entries<Delivery>())
            entry.Entity.ClearEvents();
    }
}
