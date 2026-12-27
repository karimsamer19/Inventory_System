using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;

namespace WarehouseModule.Infrastructure.Persistence.UnitOfWork;

public class CommitChanges(WarehouseDbContext context) : ICommitChanges
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }
}
