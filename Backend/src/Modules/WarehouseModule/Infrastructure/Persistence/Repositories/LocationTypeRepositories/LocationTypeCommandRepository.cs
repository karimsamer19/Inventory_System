using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.LocationTypeRepositories;

public class LocationTypeCommandRepository(WarehouseDbContext context) : ILocationTypeCommandRepository
{
    public async Task AddAsync(LocationType locationType, CancellationToken cancellationToken = default)
    {
        await context.AddAsync(locationType, cancellationToken);
    }

    public void Remove(LocationType locationType)
    {
        context.Remove(locationType);
    }
}
