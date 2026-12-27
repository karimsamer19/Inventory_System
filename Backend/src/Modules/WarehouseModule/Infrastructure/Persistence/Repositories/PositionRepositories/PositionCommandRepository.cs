using System;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.PositionRepositories;

public class PositionCommandRepository : IPositionCommandRepository
{
    public Task AddAsync(Position position, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public void Remove(Position position)
    {
        throw new NotImplementedException();
    }
}
