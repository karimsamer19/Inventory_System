using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;

public interface ILocationTypeCommandRepository
{
    Task AddAsync(LocationType locationType, CancellationToken cancellationToken = default);
    void Remove(LocationType locationType);
}
