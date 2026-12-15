namespace UserModule.Application.Interfaces.Persistence.UnitOfWork;

public interface ICommitChanges
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}