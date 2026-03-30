using System.Text.Json;
using Common.Domain.Events;
using Common.Domain.Outbox;
using Customers.Infrastructure.Persistence;
using Deliveries.Infrastructure.Persistence;
using Materials.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TrainingTask.Outbox;

/// <summary>
/// W tle odczytuje nieprzetworzone wiadomości z Outbox (Deliveries, Customers, Materials) i publikuje je do RabbitMQ przez MassTransit.
/// </summary>
public sealed class OutboxProcessorHostedService : BackgroundService
{
    private const int BatchSize = 50;
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxProcessorHostedService> _logger;

    public OutboxProcessorHostedService(IServiceScopeFactory scopeFactory, ILogger<OutboxProcessorHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas przetwarzania Outbox");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task ProcessOutboxAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var eventPublisher = scope.ServiceProvider.GetRequiredService<IEventPublisher>();

        var deliveriesContext = scope.ServiceProvider.GetRequiredService<DeliveriesDbContext>();
        await ProcessOutboxMessagesAsync(
            deliveriesContext,
            deliveriesContext.OutboxMessages,
            "Deliveries",
            eventPublisher,
            cancellationToken);

        var customersContext = scope.ServiceProvider.GetRequiredService<CustomersDbContext>();
        await ProcessOutboxMessagesAsync(
            customersContext,
            customersContext.OutboxMessages,
            "Customers",
            eventPublisher,
            cancellationToken);

        var materialsContext = scope.ServiceProvider.GetRequiredService<MaterialsDbContext>();
        await ProcessOutboxMessagesAsync(
            materialsContext,
            materialsContext.OutboxMessages,
            "Materials",
            eventPublisher,
            cancellationToken);
    }

    private async Task ProcessOutboxMessagesAsync<TMessage>(
        DbContext dbContext,
        DbSet<TMessage> outbox,
        string moduleName,
        IEventPublisher eventPublisher,
        CancellationToken cancellationToken)
        where TMessage : OutboxMessageBase
    {
        var pending = await outbox
            .Where(m => m.ProcessedAt == null)
            .OrderBy(m => m.CreatedAt)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in pending)
        {
            try
            {
                var type = Type.GetType(message.EventType);
                if (type is null)
                {
                    _logger.LogWarning(
                        "[{Module}] Nie znaleziono typu {EventType} dla wiadomości Outbox {Id}",
                        moduleName, message.EventType, message.Id);
                    continue;
                }

                var payload = JsonSerializer.Deserialize(message.Payload, type, JsonOptions);
                if (payload is null)
                {
                    _logger.LogWarning("[{Module}] Nie udało się zdeserializować wiadomości Outbox {Id}", moduleName, message.Id);
                    continue;
                }

                await eventPublisher.PublishAsync(payload, cancellationToken);
                message.ProcessedAt = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{Module}] Błąd publikacji wiadomości Outbox {Id}, ponowienie przy następnym cyklu", moduleName, message.Id);
            }
        }

        if (pending.Count > 0)
            await dbContext.SaveChangesAsync(cancellationToken);
    }
}
