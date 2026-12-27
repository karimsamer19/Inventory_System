using System;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.WarehouseRepositories;

public class WarehouseCommandRepository(WarehouseDbContext context) : IWarehouseCommandRepository
{
    public async Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken = default)
    {
        await context.AddAsync(warehouse, cancellationToken);
    }

    public void Remove(Warehouse warehouse)
    {
        context.Remove(warehouse);
    }
}
