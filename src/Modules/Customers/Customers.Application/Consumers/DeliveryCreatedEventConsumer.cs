using Common.Application.Events;
using Customers.Domain.Repositories;
using Deliveries.InternalShared.Events;
using Microsoft.Extensions.Logging;

namespace Customers.Application.Consumers;

/// <summary>
/// Konsument: event DeliveryCreated – aktualizuje licznik dostaw klienta.
/// </summary>
public sealed class DeliveryCreatedEventConsumer : EventConsumerBase<DeliveryCreatedEvent>
{
    private readonly ICustomerRepository _customerRepository;

    public DeliveryCreatedEventConsumer(ILogger<DeliveryCreatedEventConsumer> logger, ICustomerRepository customerRepository)
        : base(logger)
    {
        _customerRepository = customerRepository;
    }

    protected override async Task ConsumeEvent(DeliveryCreatedEvent message, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(message.CustomerId, cancellationToken);
        if (customer is null)
            return;

        customer.RecordDeliveryCreated();
        await _customerRepository.SaveChangesAsync(cancellationToken);
    }
}
