using Common.Application.Cqrs;
using Deliveries.Domain.Repositories;
using Deliveries.InternalShared.Queries;
using Deliveries.Shared.Dtos;
using Mapster;

namespace Deliveries.Application.Queries;

/// <summary>
/// Handler zapytania pobierającego dostawę po identyfikatorze.
/// </summary>
public sealed class GetDeliveryByIdQueryHandler : IQueryHandler<GetDeliveryByIdQuery, DeliveryDto?>
{
    private readonly IDeliveryRepository _repository;

    public GetDeliveryByIdQueryHandler(IDeliveryRepository repository)
    {
        _repository = repository;
    }

    public async Task<DeliveryDto?> Handle(
        GetDeliveryByIdQuery request,
        CancellationToken cancellationToken)
    {
        var delivery = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return delivery?.Adapt<DeliveryDto>();
    }
}
