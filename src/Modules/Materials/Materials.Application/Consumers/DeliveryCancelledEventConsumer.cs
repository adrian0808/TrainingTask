using Common.Application.Events;
using Deliveries.InternalShared.Events;
using Materials.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Materials.Application.Consumers;

/// <summary>
/// Konsument: event DeliveryCancelled – korekta łącznej ilości przyjętej per surowiec.
/// </summary>
public sealed class DeliveryCancelledEventConsumer : EventConsumerBase<DeliveryCancelledEvent>
{
    private readonly IMaterialRepository _materialRepository;

    public DeliveryCancelledEventConsumer(ILogger<DeliveryCancelledEventConsumer> logger, IMaterialRepository materialRepository)
        : base(logger)
    {
        _materialRepository = materialRepository;
    }

    protected override async Task ConsumeEvent(DeliveryCancelledEvent message, CancellationToken cancellationToken)
    {
        foreach (var item in message.Items)
        {
            var material = await _materialRepository.GetByIdAsync(item.MaterialId, cancellationToken);
            if (material is null)
                continue;

            material.SubtractReceivedQuantity(item.Quantity);
        }

        await _materialRepository.SaveChangesAsync(cancellationToken);
    }
}
