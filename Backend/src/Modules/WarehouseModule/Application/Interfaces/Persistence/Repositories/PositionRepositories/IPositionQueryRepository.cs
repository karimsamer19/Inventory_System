using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;

public interface IPosititionQueryRepository
{
    Task<ICollection<Position>> Positions(CancellationToken cancellationToken = default);
    Task<Position?> FindPositionById(Guid id, CancellationToken cancellationToken = default);
    Task<Position?> FindPositionByName(string name, CancellationToken cancellationToken = default);
}
