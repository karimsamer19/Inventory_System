using System;
using ProductModule.Application.Persistence.UnitOfWork;
using ProductModule.Infrastructure.Persistence;

namespace ProductModule.Infrastructure.UnitOfWork;

public class CommitChanges(ProductDbContext context) : ICommitChanges
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
