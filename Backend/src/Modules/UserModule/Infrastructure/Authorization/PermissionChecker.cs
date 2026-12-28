using BuildingBlocks.Application.Authorization;
using Microsoft.EntityFrameworkCore;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Authorization;

public sealed class PermissionChecker : IPermissionChecker
{
    private readonly UserDbContext _context;

    public PermissionChecker(UserDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasPermissionAsync(
        string userId,
        string permission,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(permission))
            return false;

        var user = await _context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user?.Role is null || !user.Role.IsActive)
            return false;

        return user.Role.Permissions.Contains(permission, StringComparer.Ordinal);
    }
}
