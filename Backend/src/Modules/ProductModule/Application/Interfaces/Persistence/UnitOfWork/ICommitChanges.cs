namespace ProductModule.Application.Persistence.UnitOfWork;

public interface ICommitChanges
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}