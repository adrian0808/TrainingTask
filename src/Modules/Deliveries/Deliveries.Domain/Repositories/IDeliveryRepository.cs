using Common.Domain.Repositories;
using Deliveries.Domain.Models;

namespace Deliveries.Domain.Repositories;

/// <summary>
/// Repozytorium agregatu Delivery. Udostępnia operacje CRUD oraz wyszukiwanie.
/// </summary>
public interface IDeliveryRepository : IBaseRepository<Delivery>
{
}
