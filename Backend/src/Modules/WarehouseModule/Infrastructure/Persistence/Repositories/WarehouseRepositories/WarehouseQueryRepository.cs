using Microsoft.EntityFrameworkCore;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.WarehouseRepositories;

public class WarehouseQueryRepository(WarehouseDbContext context) : IWarehouseQueryRepository
{
    public async Task<ICollection<Warehouse>> Warehouses(CancellationToken cancellationToken = default)
    {
        return await context.Warehouses.AsNoTracking().ToListAsync(cancellationToken);
    }
    public async Task<Warehouse?> FindWarehouseById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Warehouses
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }
    public async Task<Warehouse?> FindWarehouseByName(string name, CancellationToken cancellationToken = default)
    {
        return await context.Warehouses
            .FirstOrDefaultAsync(w => w.Name == name, cancellationToken);
    }
    public async Task<Warehouse?> FindWarehouseByCode(string code, CancellationToken cancellationToken = default)
    {
        return await context.Warehouses
            .FirstOrDefaultAsync(w => w.Code == code, cancellationToken);
    }

    public async Task<bool> ExistsWarehouseById(Guid id, CancellationToken cancellationToken = default)
    {
        
        return await context.Warehouses
            .AnyAsync(w => w.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsWarehouseByName(string name, CancellationToken cancellationToken = default)
    {
        
        return await context.Warehouses
            .AnyAsync(w => w.Name == name, cancellationToken);
    }

    public async Task<bool> ExistsWarehouseByCode(string code, CancellationToken cancellationToken = default)
    {
        
        return await context.Warehouses
            .AnyAsync(w => w.Code == code, cancellationToken);
    }
}
