using System;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;

public interface IPositionCommandRepository
{
    Task AddAsync(Position position, CancellationToken cancellationToken = default);
    void Remove(Position position);
}
