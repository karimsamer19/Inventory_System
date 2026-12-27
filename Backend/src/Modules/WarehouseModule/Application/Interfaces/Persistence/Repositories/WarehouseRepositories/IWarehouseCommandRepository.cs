using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;

public interface IWarehouseCommandRepository
{
    Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken = default);
    void Remove(Warehouse warehouse);
}
