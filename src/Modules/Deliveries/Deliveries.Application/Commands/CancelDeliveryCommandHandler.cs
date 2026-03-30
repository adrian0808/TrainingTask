using Common.Application.Cqrs;
using Common.Domain.Exceptions;
using Deliveries.Domain.Models;
using Deliveries.Domain.Repositories;
using Deliveries.InternalShared.Commands;

namespace Deliveries.Application.Commands;

/// <summary>
/// Handler komendy anulowania dostawy (soft delete).
/// </summary>
public sealed class CancelDeliveryCommandHandler : ICommandHandler<CancelDeliveryCommand>
{
    private readonly IDeliveryRepository _repository;

    public CancelDeliveryCommandHandler(IDeliveryRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        CancelDeliveryCommand request,
        CancellationToken cancellationToken)
    {
        var delivery = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (delivery is null)
            throw new EntityNotFoundException<Delivery>(request.Id);

        delivery.Cancel();

        await _repository.SaveChangesAsync(cancellationToken);
    }
}

/// <summary>
/// Handler komendy przywrócenia dostawy po anulowaniu.
/// </summary>
public sealed class RestoreDeliveryCommandHandler : ICommandHandler<RestoreDeliveryCommand>
{
    private readonly IDeliveryRepository _repository;

    public RestoreDeliveryCommandHandler(IDeliveryRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        RestoreDeliveryCommand request,
        CancellationToken cancellationToken)
    {
        var delivery = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (delivery is null)
            throw new EntityNotFoundException<Delivery>(request.Id);

        delivery.Restore();
        await _repository.SaveChangesAsync(cancellationToken);
    }
}

/// <summary>
/// Handler komendy oznaczenia dostawy jako zakończonej.
/// </summary>
public sealed class CompleteDeliveryCommandHandler : ICommandHandler<CompleteDeliveryCommand>
{
    private readonly IDeliveryRepository _repository;

    public CompleteDeliveryCommandHandler(IDeliveryRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        CompleteDeliveryCommand request,
        CancellationToken cancellationToken)
    {
        var delivery = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (delivery is null)
            throw new EntityNotFoundException<Delivery>(request.Id);

        delivery.Complete();
        await _repository.SaveChangesAsync(cancellationToken);
    }
}
