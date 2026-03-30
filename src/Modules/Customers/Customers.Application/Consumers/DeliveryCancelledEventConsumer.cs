using Common.Application.Events;
using Customers.Domain.Repositories;
using Deliveries.InternalShared.Events;
using Microsoft.Extensions.Logging;

namespace Customers.Application.Consumers;

/// <summary>
/// Konsument: event DeliveryCancelled – korekta licznika dostaw klienta.
/// </summary>
public sealed class DeliveryCancelledEventConsumer : EventConsumerBase<DeliveryCancelledEvent>
{
    private readonly ICustomerRepository _customerRepository;

    public DeliveryCancelledEventConsumer(ILogger<DeliveryCancelledEventConsumer> logger, ICustomerRepository customerRepository)
        : base(logger)
    {
        _customerRepository = customerRepository;
    }

    protected override async Task ConsumeEvent(DeliveryCancelledEvent message, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(message.CustomerId, cancellationToken);
        if (customer is null)
            return;

        customer.RecordDeliveryCancelled();
        await _customerRepository.SaveChangesAsync(cancellationToken);
    }
}
