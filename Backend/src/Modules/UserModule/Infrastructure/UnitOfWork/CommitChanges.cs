using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.UnitOfWork;

public class CommitChanges(UserDbContext context) : ICommitChanges
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
