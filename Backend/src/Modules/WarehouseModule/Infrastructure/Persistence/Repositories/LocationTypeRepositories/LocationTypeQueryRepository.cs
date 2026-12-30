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
}
