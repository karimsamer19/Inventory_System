using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class PermissionCommandRepository(UserDbContext context) : IPermissionCommandRepository
{

    public async Task<EnRepositoryResults> CreateAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        await context.permissions.AddAsync(permission, cancellationToken);
        var result = await context.SaveChangesAsync(cancellationToken);

        return RepositoryResults.ReturnResult(result);
    }
    public async Task<EnRepositoryResults> UpdateAsync(Guid permissionId, Permission permission, CancellationToken cancellationToken = default)
    {
        var existingPermission = await context.permissions.FindAsync([permissionId], cancellationToken);

        ArgumentNullException.ThrowIfNull(permission);
        if (existingPermission == null) return EnRepositoryResults.NotFound;

        existingPermission?.UpdateTitle(permission.Title);
        existingPermission?.UpdateDescription(permission.Description);

        var result = await context.SaveChangesAsync(cancellationToken);

        return RepositoryResults.ReturnResult(result);
    }

    public async Task<EnRepositoryResults> DeleteAsync(Guid permissionId, CancellationToken cancellationToken = default)
    {
        var permission = await context.permissions.FindAsync([permissionId], cancellationToken);
        if (permission == null) return EnRepositoryResults.NotFound;

        context.permissions.Remove(permission);
        var result = await context.SaveChangesAsync(cancellationToken);

        return RepositoryResults.ReturnResult(result);
    }
}
