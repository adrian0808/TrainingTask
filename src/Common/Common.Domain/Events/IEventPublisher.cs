namespace Common.Domain.Events;

/// <summary>
/// Abstrakcja publikacji eventów (np. do RabbitMQ przez MassTransit).
/// </summary>
public interface IEventPublisher
{
    /// <summary>
    /// Publikuje event.
    /// </summary>
    /// <param name="event">Obiekt eventu.</param>
    /// <param name="cancellationToken">Token anulowania.</param>
    Task PublishAsync(object @event, CancellationToken cancellationToken = default);
}
