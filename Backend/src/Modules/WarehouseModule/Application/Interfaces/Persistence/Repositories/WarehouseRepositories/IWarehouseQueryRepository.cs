using System;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;

public interface IWarehouseQueryRepository
{
    Task<ICollection<Warehouse>> Warehouses(CancellationToken cancellationToken = default);
    Task<Warehouse?> FindWarehouseById(Guid id, CancellationToken cancellationToken = default);
    Task<Warehouse?> FindWarehouseByName(string name, CancellationToken cancellationToken = default);
    Task<Warehouse?> FindWarehouseByCode(string code, CancellationToken cancellationToken = default);
}
