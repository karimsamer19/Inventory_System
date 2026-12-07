using System;

namespace UserModule.Application.Interfaces.UnitOfWork;

public interface ICommitChanges
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}