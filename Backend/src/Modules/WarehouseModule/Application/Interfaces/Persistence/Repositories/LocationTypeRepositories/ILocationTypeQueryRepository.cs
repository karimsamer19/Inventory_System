using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;

public interface ILocationTypeQueryRepository
{
    Task<ICollection<LocationType>> LocationTypes(CancellationToken cancellationToken = default);
    Task<LocationType?> FindLocationTypeById(Guid id, CancellationToken cancellationToken = default);
    Task<LocationType?> FindLocationTypeByName(string name, CancellationToken cancellationToken = default);
    Task<bool> AnyLocationTypeById(Guid id, CancellationToken cancellationToken = default);
    Task<bool> AnyLocationTypeByName(string name, CancellationToken cancellationToken = default);
    Task<bool> IsUsedAsChildAsync(Guid typeId, CancellationToken cancellationToken = default);
}
