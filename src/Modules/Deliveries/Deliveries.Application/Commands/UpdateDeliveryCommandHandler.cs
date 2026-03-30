using Common.Application.Cqrs;
using Common.Domain.Exceptions;
using Deliveries.Domain.Models;
using Deliveries.Domain.Repositories;
using Deliveries.InternalShared.Commands;
using Materials.Domain.Models;
using Materials.Domain.Repositories;

namespace Deliveries.Application.Commands;

/// <summary>
/// Handler komendy aktualizacji dostawy.
/// </summary>
public sealed class UpdateDeliveryCommandHandler : ICommandHandler<UpdateDeliveryCommand>
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly IMaterialRepository _materialRepository;

    public UpdateDeliveryCommandHandler(
        IDeliveryRepository deliveryRepository,
        IMaterialRepository materialRepository)
    {
        _deliveryRepository = deliveryRepository;
        _materialRepository = materialRepository;
    }

    public async Task Handle(
        UpdateDeliveryCommand request,
        CancellationToken cancellationToken)
    {
        var delivery = await _deliveryRepository.GetByIdAsync(request.Id, cancellationToken);
        if (delivery is null)
            throw new EntityNotFoundException<Delivery>(request.Id);

        var itemsList = request.Items.ToList();
        foreach (var item in itemsList)
        {
            var material = await _materialRepository.GetByIdAsync(item.MaterialId, cancellationToken);
            if (material is null)
                throw new EntityNotFoundException<Material>(item.MaterialId);

            if (!material.IsActive)
                throw new InvalidFormatException(nameof(item.MaterialId), $"Surowiec {item.MaterialId} jest nieaktywny i nie może być użyty w dostawie.");
        }

        var items = itemsList.Select(i => (i.MaterialId, i.Quantity));
        var deliveryDateUtc = NormalizeToUtc(request.DeliveryDate);
        delivery.Update(deliveryDateUtc, items);

        await _deliveryRepository.SaveChangesAsync(cancellationToken);
    }

    private static DateTime NormalizeToUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
