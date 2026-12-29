using System;
using Microsoft.EntityFrameworkCore;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.LocationRepositories;

public class LocationQueryRepository(WarehouseDbContext context) : ILocationQueryRepository
{
    public async Task<ICollection<Location>> Locations(CancellationToken cancellationToken = default)
    {
        return await context.Locations.AsNoTracking().ToListAsync(cancellationToken);
    }
    public async Task<Location?> FindLocationById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Locations

            .Include(l => l.Children)
            .Include(l => l.Warehouse)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }
    public async Task<Location?> FindLocationByName(string name, CancellationToken cancellationToken = default)
    {
        return await context.Locations
            .AsNoTracking()
            .Include(l => l.Children)
            .Include(l => l.Warehouse)
            .FirstOrDefaultAsync(l => l.Name == name, cancellationToken);
    }
    public async Task<Location?> FindLocationByCode(string code, CancellationToken cancellationToken = default)
    {
        return await context.Locations
            .AsNoTracking()
            .Include(l => l.Children)
            .Include(l => l.Warehouse)
            .FirstOrDefaultAsync(l => l.Code == code, cancellationToken);
    }

    public async Task<bool> ExistsLocationById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Locations.AsNoTracking().AnyAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsLocationByName(string name, CancellationToken cancellationToken = default)
    {
        return await context.Locations.AsNoTracking().AnyAsync(l => l.Name == name, cancellationToken);
    }

    public async Task<bool> ExistsLocationByCode(string code, CancellationToken cancellationToken = default)
    {
        return await context.Locations.AsNoTracking().AnyAsync(l => l.Code == code, cancellationToken);
    }
}
