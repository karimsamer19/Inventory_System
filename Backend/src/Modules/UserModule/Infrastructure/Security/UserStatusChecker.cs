using System;
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Interfaces.Security;
using UserModule.Domain.Enums;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Security;

public class UserStatusChecker(UserDbContext context) : IUserStatusChecker
{
    public async Task<bool> IsActiveAsync(string userId, CancellationToken cancellationToken)
    {
        return await context.Users.AnyAsync(u => u.Id == userId && u.Status == UserStatus.Active, cancellationToken);
    }
}
