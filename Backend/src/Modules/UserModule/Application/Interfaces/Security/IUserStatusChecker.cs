using System;

namespace UserModule.Application.Interfaces.Security;

public interface IUserStatusChecker
{
    Task<bool> IsActiveAsync(string userId, CancellationToken cancellationToken);
}
