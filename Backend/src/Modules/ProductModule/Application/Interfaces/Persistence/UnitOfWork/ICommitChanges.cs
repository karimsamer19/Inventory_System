namespace ProductModule.Application.Interfaces.Persistence.UnitOfWork;

public interface ICommitChanges
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}