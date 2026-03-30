using Common.Domain.Events;
using MassTransit;

namespace Common.Application.Events;

/// <summary>
/// Implementacja <see cref="IEventPublisher"/> przez MassTransit <see cref="IPublishEndpoint"/>.
/// </summary>
public sealed class MassTransitEventPublisher : IEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitEventPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    /// <inheritdoc />
    public Task PublishAsync(object @event, CancellationToken cancellationToken = default)
    {
        return _publishEndpoint.Publish(@event, cancellationToken);
    }
}
