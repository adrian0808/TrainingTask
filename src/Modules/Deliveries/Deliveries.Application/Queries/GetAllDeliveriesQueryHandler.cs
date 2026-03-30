using Common.Application.Cqrs;
using Deliveries.Domain;
using Deliveries.Domain.Repositories;
using Deliveries.InternalShared.Queries;
using Deliveries.Shared.Dtos;
using Mapster;

namespace Deliveries.Application.Queries;

/// <summary>
/// Handler zapytania pobierającego listę dostaw.
/// </summary>
public sealed class GetAllDeliveriesQueryHandler : IQueryHandler<GetAllDeliveriesQuery, IReadOnlyList<DeliveryDto>>
{
    private readonly IDeliveryRepository _repository;

    public GetAllDeliveriesQueryHandler(IDeliveryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<DeliveryDto>> Handle(
        GetAllDeliveriesQuery request,
        CancellationToken cancellationToken)
    {
        var deliveries = await _repository.GetAllAsync(cancellationToken);
        var list = deliveries.Adapt<List<DeliveryDto>>();

        if (!request.IncludeCancelled)
            list = list.Where(d => !string.Equals(d.Status, DeliveryStatus.Cancelled.ToString(), StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<DeliveryStatus>(request.Status, ignoreCase: true, out var status))
        {
            return list.Where(d => d.Status == status.ToString()).ToList();
        }

        return list;
    }
}
