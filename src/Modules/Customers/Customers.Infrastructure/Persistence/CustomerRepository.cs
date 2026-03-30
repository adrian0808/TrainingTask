using System.Text.Json;
using Customers.Domain.Models;
using Customers.Domain.Repositories;
using Customers.Domain.ValueObjects;
using Customers.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Customers.Infrastructure.Persistence;

/// <summary>
/// Implementacja repozytorium klientów z użyciem EF Core.
/// Eventy domenowe są zapisywane do Outbox w tej samej transakcji; wysyłka do RabbitMQ odbywa się przez Outbox processor.
/// </summary>
public sealed class CustomerRepository : ICustomerRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomersDbContext _context;

    public CustomerRepository(CustomersDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
        => await GetAllAsync(includeDeleted: false, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Customer>> GetAllAsync(bool includeDeleted, CancellationToken cancellationToken = default)
    {
        var query = _context.Customers.AsQueryable();
        if (!includeDeleted)
            query = query.Where(c => !c.IsDeleted);
        return await query.ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddAsync(Customer aggregate, CancellationToken cancellationToken = default)
    {
        await _context.Customers.AddAsync(aggregate, cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await GetByIdAsync(id, cancellationToken);
        if (customer is not null)
        {
            // Oznacz klienta jako usuniętego (dodaje event domenowy)
            customer.MarkAsDeleted();
        }
    }

    /// <inheritdoc />
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = _context.ChangeTracker
            .Entries<Customer>()
            .Where(e => e.Entity.Events.Any())
            .SelectMany(e => e.Entity.Events)
            .ToList();

        var now = DateTime.UtcNow;
        foreach (var domainEvent in domainEvents)
        {
            var eventType = domainEvent.GetType();
            var payload = JsonSerializer.Serialize(domainEvent, eventType, JsonOptions);
            _context.OutboxMessages.Add(new CustomerOutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = eventType.AssemblyQualifiedName ?? eventType.FullName ?? eventType.Name,
                Payload = payload,
                CreatedAt = now,
                ProcessedAt = null
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        foreach (var entry in _context.ChangeTracker.Entries<Customer>())
            entry.Entity.ClearEvents();
    }

    /// <inheritdoc />
    public async Task<Customer?> GetByPeselAsync(Pesel pesel, CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.Pesel.Value == pesel.Value, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Customer?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.Email.Value == email.Value, cancellationToken);
    }
}
