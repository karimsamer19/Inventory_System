using System;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;

public interface ILocationQueryRepository
{
    Task<ICollection<Location>> Locations(CancellationToken cancellationToken = default);
    Task<ICollection<Location>> GetLocationsByWarehouseId(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<ICollection<Location>> GetChildrenByParentId(Guid parentLocationId, CancellationToken cancellationToken = default);
    Task<ICollection<Location>> GetLocationsByTypeId(Guid locationTypeId, CancellationToken cancellationToken = default);
    Task<Location?> FindLocationById(Guid id, CancellationToken cancellationToken = default);
    Task<Location?> FindLocationByName(string name, CancellationToken cancellationToken = default);
    Task<Location?> FindLocationByCode(string code, CancellationToken cancellationToken = default);
    Task<bool> AnyLocationById(Guid id, CancellationToken cancellationToken = default);
    Task<bool> AnyLocationByName(string name, CancellationToken cancellationToken = default);
    Task<bool> AnyLocationByCode(string code, CancellationToken cancellationToken = default);
    Task<bool> AnyWithTypeIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> AnyChildOfTypeAsync(Guid parentTypeId, Guid childTypeId, CancellationToken cancellationToken = default);
    Task<bool> AnyLocationOfTypeAsync(Guid locationTypeId, CancellationToken cancellationToken = default);
    Task<bool> AnyLocationInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<bool> AnyActiveLocationInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<bool> AnyNonArchivedLocationInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<bool> IsDescendantAsync(Guid ancestorId, Guid targetId, CancellationToken cancellationToken = default);
}
