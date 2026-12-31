using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;

public interface ILocationTypeQueryRepository
{
    Task<ICollection<LocationType>> LocationTypes(CancellationToken cancellationToken = default);
    Task<LocationType?> FindById(Guid id, CancellationToken cancellationToken = default);
    Task<LocationType?> FindByName(string name, CancellationToken cancellationToken = default);
    Task<bool> AnyById(Guid id, CancellationToken cancellationToken = default);
    Task<bool> AnyByName(string name, CancellationToken cancellationToken = default);
    Task<bool> IsUsedAsChildAsync(Guid typeId, CancellationToken cancellationToken = default);
    Task<bool> IsDescendantAsync(Guid ancestorId, Guid targetId, CancellationToken cancellationToken);
}
