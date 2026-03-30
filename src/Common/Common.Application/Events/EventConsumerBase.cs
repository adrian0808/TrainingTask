using MassTransit;
using Microsoft.Extensions.Logging;

namespace Common.Application.Events;

/// <summary>
/// Bazowa klasa dla konsumentów MassTransit – obsługa eventów z RabbitMQ z logowaniem.
/// </summary>
/// <typeparam name="TEvent">Typ eventu (np. DeliveryCreatedEvent).</typeparam>
public abstract class EventConsumerBase<TEvent> : IConsumer<TEvent>
    where TEvent : class
{
    protected ILogger Logger { get; }

    protected EventConsumerBase(ILogger logger)
    {
        Logger = logger;
    }

    public async Task Consume(ConsumeContext<TEvent> context)
    {
        try
        {
            await ConsumeEvent(context.Message, context.CancellationToken);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Błąd podczas przetwarzania eventu {EventType}", typeof(TEvent).Name);
            throw;
        }
    }

    /// <summary>
    /// Implementacja obsługi eventu w module.
    /// </summary>
    protected abstract Task ConsumeEvent(TEvent message, CancellationToken cancellationToken);
}
