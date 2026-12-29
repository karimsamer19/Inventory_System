using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;

public interface ILocationTypeQueryRepository
{
    Task<ICollection<LocationType>> LocationTypes(CancellationToken cancellationToken = default);
    Task<LocationType?> FindLocationTypeById(Guid id, CancellationToken cancellationToken = default);
    Task<LocationType?> FindLocationTypeByName(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsLocationTypeById(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsLocationTypeByName(string name, CancellationToken cancellationToken = default);
}
