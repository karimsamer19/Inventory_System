using Microsoft.EntityFrameworkCore;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.LocationTypeRepositories;

public class LocationTypeQueryRepository(WarehouseDbContext context) : ILocationTypeQueryRepository
{
    public async Task<ICollection<LocationType>> LocationTypes(CancellationToken cancellationToken = default)
    {
        return await context.LocationTypes.AsNoTracking().ToListAsync(cancellationToken);
    }
    public async Task<LocationType?> FindById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.LocationTypes
            .Include(lt => lt.AllowedChildren)
            .FirstOrDefaultAsync(lt => lt.Id == id, cancellationToken);
    }
    public async Task<LocationType?> FindByName(string name, CancellationToken cancellationToken = default)
    {
        return await context.LocationTypes
            .AsNoTracking()
            .Include(lt => lt.AllowedChildren)
            .FirstOrDefaultAsync(lt => lt.Name == name, cancellationToken);
    }

    public async Task<bool> AnyById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.LocationTypes
            .AsNoTracking()
            .AnyAsync(lt => lt.Id == id, cancellationToken);
    }

    public async Task<bool> AnyByName(string name, CancellationToken cancellationToken = default)
    {
        return await context.LocationTypes
            .AsNoTracking()
            .AnyAsync(lt => lt.Name == name, cancellationToken);
    }

    public Task<bool> IsUsedAsChildAsync(Guid typeId, CancellationToken cancellationToken = default)
    {
        return context.LocationTypes.AnyAsync(
            lt => lt.AllowedChildren.Any(r => r.ChildTypeId == typeId), cancellationToken);
    }

    // Check if the targetId is a descendant of ancestorId
    public async Task<bool> IsDescendantAsync(Guid ancestorId, Guid targetId, CancellationToken cancellationToken)
    {
        HashSet<Guid> visited = [ancestorId];
        List<Guid> currentLevel = [ancestorId];

        while (currentLevel.Count > 0)
        {
            // Find all children of the current level
            List<Guid> children = await context.LocationTypeRules
                .AsNoTracking()
                .Where(r => currentLevel.Contains(r.ParentTypeId))
                .Select(r => r.ChildTypeId)
                .ToListAsync(cancellationToken);

            // Check if the targetId is in the children of the current level
            if (children.Contains(targetId))
                return true;

            // Add children to the visited set and current level
            // Returns false if the Id was already visited
            currentLevel = [.. children.Where(visited.Add)];
        }

        return false;
    }
}
