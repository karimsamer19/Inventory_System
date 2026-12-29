using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;

public interface IPositionQueryRepository
{
    Task<ICollection<Position>> Positions(CancellationToken cancellationToken = default);
    Task<Position?> FindPositionById(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsPositionById(Guid id, CancellationToken cancellationToken = default);
    Task<Position?> FindPositionByName(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsPositionByName(string name, CancellationToken cancellationToken = default);
}
