using System;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.LocationRepositories;

public class LocationCommandRepository(WarehouseDbContext context) : ILocationCommandRepository
{
    public async Task AddAsync(Location location, CancellationToken cancellationToken = default)
    {
        await context.AddAsync(location, cancellationToken);
    }

    public void Remove(Location location)
    {
        context.Remove(location);
    }
}
