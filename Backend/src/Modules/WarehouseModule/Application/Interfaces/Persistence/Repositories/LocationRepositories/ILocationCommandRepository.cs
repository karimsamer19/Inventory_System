using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;

public interface ILocationCommandRepository
{
    Task AddAsync(Location location, CancellationToken cancellationToken = default);
    void Remove(Location location);
}
