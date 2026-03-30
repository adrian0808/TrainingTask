using System.Text.Json;
using Materials.Domain.Models;
using Materials.Domain.Repositories;
using Materials.Domain.ValueObjects;
using Materials.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Materials.Infrastructure.Persistence;

/// <summary>
/// Implementacja repozytorium surowców z użyciem EF Core.
/// Eventy domenowe są zapisywane do Outbox w tej samej transakcji; wysyłka do RabbitMQ odbywa się przez Outbox processor.
/// </summary>
public sealed class MaterialRepository : IMaterialRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly MaterialsDbContext _context;

    public MaterialRepository(MaterialsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<Material?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Materials
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Material>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Materials
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Material?> GetByCodeAsync(MaterialCode code, CancellationToken cancellationToken = default)
    {
        return await _context.Materials
            .FirstOrDefaultAsync(m => m.Code.Value == code.Value, cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddAsync(Material aggregate, CancellationToken cancellationToken = default)
    {
        await _context.Materials.AddAsync(aggregate, cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var material = await GetByIdAsync(id, cancellationToken);
        if (material is not null)
        {
            // Soft delete – oznacz jako nieaktywny (dodaje event domenowy)
            material.Deactivate();
            // Encja pozostaje w bazie; SaveChanges zapisze IsActive = false
        }
    }

    /// <inheritdoc />
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = _context.ChangeTracker
            .Entries<Material>()
            .Where(e => e.Entity.Events.Any())
            .SelectMany(e => e.Entity.Events)
            .ToList();

        var now = DateTime.UtcNow;
        foreach (var domainEvent in domainEvents)
        {
            var eventType = domainEvent.GetType();
            var payload = JsonSerializer.Serialize(domainEvent, eventType, JsonOptions);
            _context.OutboxMessages.Add(new MaterialOutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = eventType.AssemblyQualifiedName ?? eventType.FullName ?? eventType.Name,
                Payload = payload,
                CreatedAt = now,
                ProcessedAt = null
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        foreach (var entry in _context.ChangeTracker.Entries<Material>())
            entry.Entity.ClearEvents();
    }
}
