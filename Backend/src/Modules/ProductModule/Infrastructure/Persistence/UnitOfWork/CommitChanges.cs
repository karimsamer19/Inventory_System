using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
namespace ProductModule.Infrastructure.Persistence.UnitOfWork;

public class CommitChanges(ProductDbContext context) : ICommitChanges
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
