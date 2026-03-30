using Common.Application.Events;
using Deliveries.InternalShared.Events;
using Materials.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Materials.Application.Consumers;

/// <summary>
/// Konsument: event DeliveryCreated – aktualizacja łącznej ilości przyjętej per surowiec.
/// </summary>
public sealed class DeliveryCreatedEventConsumer : EventConsumerBase<DeliveryCreatedEvent>
{
    private readonly IMaterialRepository _materialRepository;

    public DeliveryCreatedEventConsumer(ILogger<DeliveryCreatedEventConsumer> logger, IMaterialRepository materialRepository)
        : base(logger)
    {
        _materialRepository = materialRepository;
    }

    protected override async Task ConsumeEvent(DeliveryCreatedEvent message, CancellationToken cancellationToken)
    {
        foreach (var item in message.Items)
        {
            var material = await _materialRepository.GetByIdAsync(item.MaterialId, cancellationToken);
            if (material is null)
                continue;

            material.AddReceivedQuantity(item.Quantity);
        }

        await _materialRepository.SaveChangesAsync(cancellationToken);
    }
}
