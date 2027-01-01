using System;
using Microsoft.EntityFrameworkCore;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.LocationRepositories;

public class LocationQueryRepository(WarehouseDbContext context) : ILocationQueryRepository
{
    public async Task<ICollection<Location>> Locations(CancellationToken cancellationToken = default)
    {
        return await context.Locations.AsNoTracking().ToListAsync(cancellationToken);
    }
    public async Task<ICollection<Location>> GetLocationsByWarehouseId(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        return await context.Locations
            .AsNoTracking()
            .Where(l => l.WarehouseId == warehouseId)
            .ToListAsync(cancellationToken);
    }
    public async Task<ICollection<Location>> GetChildrenByParentId(Guid parentLocationId, CancellationToken cancellationToken = default)
    {
        return await context.Locations
            .AsNoTracking()
            .Where(l => l.ParentLocationId == parentLocationId)
            .ToListAsync(cancellationToken);
    }
    public async Task<ICollection<Location>> GetLocationsByTypeId(Guid locationTypeId, CancellationToken cancellationToken = default)
    {
        return await context.Locations
            .AsNoTracking()
            .Where(l => l.LocationTypeId == locationTypeId)
            .ToListAsync(cancellationToken);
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
    public async Task<bool> AnyLocationById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Locations.AnyAsync(l => l.Id == id, cancellationToken);
    }
    public async Task<bool> AnyLocationByName(string name, CancellationToken cancellationToken = default)
    {
        return await context.Locations.AnyAsync(l => l.Name == name, cancellationToken);
    }
    public async Task<bool> AnyLocationByCode(string code, CancellationToken cancellationToken = default)
    {
        return await context.Locations.AnyAsync(l => l.Code == code, cancellationToken);
    }
    public async Task<bool> AnyWithTypeIdAsync(Guid locationTypeId, CancellationToken cancellationToken = default)
    {
        return await context.Locations.AnyAsync(l => l.LocationTypeId == locationTypeId, cancellationToken);
    }
    public Task<bool> AnyChildOfTypeAsync(Guid parentTypeId, Guid childTypeId, CancellationToken cancellationToken = default)
    {
        return context.Locations.AnyAsync(
            l => l.LocationTypeId == childTypeId
                && l.ParentLocation != null
                && l.ParentLocation.LocationTypeId == parentTypeId,
            cancellationToken
        );
    }

    public Task<bool> AnyLocationOfTypeAsync(Guid locationTypeId, CancellationToken cancellationToken = default)
    {
        return context.Locations.AnyAsync(l => l.LocationTypeId == locationTypeId, cancellationToken);
    }

    public Task<bool> AnyLocationInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        return context.Locations.AsNoTracking().AnyAsync(l => l.WarehouseId == warehouseId, cancellationToken);
    }

    public Task<bool> AnyActiveLocationInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        return context.Locations.AsNoTracking().AnyAsync(
            l => l.WarehouseId == warehouseId && l.Status == LocationStatus.Active,
            cancellationToken);
    }

    public Task<bool> AnyNonArchivedLocationInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        return context.Locations.AsNoTracking().AnyAsync(
            l => l.WarehouseId == warehouseId && l.Status != LocationStatus.Archived,
            cancellationToken);
    }

    public async Task<bool> IsDescendantAsync(Guid ancestorId, Guid targetId, CancellationToken cancellationToken = default)
    {
        HashSet<Guid> visited = [ancestorId];
        List<Guid> currentLevel = [ancestorId];

        while (currentLevel.Count > 0)
        {
            List<Guid> children = await context.Locations
                .AsNoTracking()
                .Where(l => l.ParentLocationId != null && currentLevel.Contains(l.ParentLocationId.Value))
                .Select(l => l.Id)
                .ToListAsync(cancellationToken);

            if (children.Contains(targetId))
                return true;

            currentLevel = [.. children.Where(visited.Add)];
        }

        return false;
    }
}
