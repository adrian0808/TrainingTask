using Common.Application.Cqrs;
using Common.Domain.Exceptions;
using Customers.Domain.Models;
using Customers.Domain.Repositories;
using Deliveries.Domain.Models;
using Deliveries.Domain.Repositories;
using Deliveries.InternalShared.Commands;
using Materials.Domain.Models;
using Materials.Domain.Repositories;

namespace Deliveries.Application.Commands;

/// <summary>
/// Handler komendy tworzenia dostawy. Sprawdza istnienie klienta i surowców, tworzy agregat i zapisuje.
/// </summary>
public sealed class CreateDeliveryCommandHandler : ICommandHandler<CreateDeliveryCommand, Guid>
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IMaterialRepository _materialRepository;

    public CreateDeliveryCommandHandler(
        IDeliveryRepository deliveryRepository,
        ICustomerRepository customerRepository,
        IMaterialRepository materialRepository)
    {
        _deliveryRepository = deliveryRepository;
        _customerRepository = customerRepository;
        _materialRepository = materialRepository;
    }

    public async Task<Guid> Handle(
        CreateDeliveryCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
            throw new EntityNotFoundException<Customer>(request.CustomerId);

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
        var id = Guid.NewGuid();
        var delivery = new Delivery(id, request.CustomerId, deliveryDateUtc, items);

        await _deliveryRepository.AddAsync(delivery, cancellationToken);
        await _deliveryRepository.SaveChangesAsync(cancellationToken);

        return id;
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
