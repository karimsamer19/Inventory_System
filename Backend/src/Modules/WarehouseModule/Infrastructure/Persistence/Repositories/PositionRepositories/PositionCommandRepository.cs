using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.PositionRepositories;

public class PositionCommandRepository(WarehouseDbContext context) : IPositionCommandRepository
{
    public async Task AddAsync(Position position, CancellationToken cancellationToken = default)
    {
        await context.Positions.AddAsync(position, cancellationToken);
    }

    public void Remove(Position position)
    {
        context.Positions.Remove(position);
    }
}
