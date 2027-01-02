using System;
using Microsoft.EntityFrameworkCore;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.PositionRepositories;

public class PositionQueryRepository(WarehouseDbContext context) : IPositionQueryRepository
{
    public async Task<ICollection<Position>> Positions(CancellationToken cancellationToken = default)
    {
        return await context.Positions.AsNoTracking().ToListAsync(cancellationToken);
    }
    public async Task<Position?> FindPositionById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Positions.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Position?> FindPositionByName(string name, CancellationToken cancellationToken = default)
    {
        return await context.Positions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Name == name, cancellationToken);
    }

    public async Task<bool> ExistsPositionById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Positions
            .AsNoTracking()
            .AnyAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsPositionByName(string name, CancellationToken cancellationToken = default)
    {
        return await context.Positions
            .AsNoTracking()
            .AnyAsync(p => p.Name == name, cancellationToken);
    }
}
