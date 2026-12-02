using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class PermissionCommandRepository(UserDbContext context) : IPermissionCommandRepository
{

    public async Task<OpreationResult> CreateAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        await context.permissions.AddAsync(permission, cancellationToken);
        var result = await context.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
    public async Task<OpreationResult> UpdateAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(permission);

        var result = await context.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }

    public async Task<OpreationResult> DeleteAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(permission);

        context.permissions.Remove(permission);

        var result = await context.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }

}
