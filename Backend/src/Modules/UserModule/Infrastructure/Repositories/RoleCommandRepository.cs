using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class RoleCommandRepository : IRoleCommandRepository
{
    private readonly UserDbContext _context;
    public RoleCommandRepository(UserDbContext context)
    {
        _context = context;
    }

    public async Task<EnRepositoryResults> CreateAsync(Role role, CancellationToken cancellationToken = default)
    {
        await _context.roles.AddAsync(role, cancellationToken);
        var result = await _context.SaveChangesAsync(cancellationToken);

        return result switch
        {
            0 => EnRepositoryResults.Failed,
            _ => EnRepositoryResults.Success,
        };
    }
    public async Task<EnRepositoryResults> UpdateAsync(Guid roleId, Role role, CancellationToken cancellationToken = default)
    {
        var existingRole = await _context.roles.FindAsync([roleId], cancellationToken);
        ArgumentNullException.ThrowIfNull(role);
        if (existingRole == null) return EnRepositoryResults.NotFound;

        existingRole?.UpdateTitle(role.Title);
        existingRole?.UpdateDescription(role.Description);

        var result = await _context.SaveChangesAsync(cancellationToken);

        return RepositoryResults.ReturnResult(result);
    }
    public async Task<EnRepositoryResults> UpdateStatusAsync(Guid roleId, RoleStatus status, CancellationToken cancellationToken = default)
    {
        var role = await _context.roles.FindAsync([roleId], cancellationToken);

        if (role == null) return EnRepositoryResults.NotFound;


        switch (status)
        {
            case RoleStatus.Active:
                role.Activate();
                break;

            case RoleStatus.InActive:
                role.Deactivate();
                break;

            default: throw new ArgumentOutOfRangeException(nameof(status));
        }
        var result = await _context.SaveChangesAsync(cancellationToken);

        return RepositoryResults.ReturnResult(result);
    }
    public async Task<EnRepositoryResults> DeleteAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await _context.roles.FindAsync([roleId], cancellationToken);
        if (role == null) return EnRepositoryResults.NotFound;

        _context.roles.Remove(role);
        var result = await _context.SaveChangesAsync(cancellationToken);

        return RepositoryResults.ReturnResult(result);
    }

    public async Task<EnRepositoryResults> AddPermissionAsync(
        Guid roleId, Guid permissionId, CancellationToken cancellationToken = default)
    {
        var role = await _context.roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role is null)
            return EnRepositoryResults.NotFound;

        role.AddPermission(permissionId);

        var result = await _context.SaveChangesAsync(cancellationToken);

        return RepositoryResults.ReturnResult(result);
    }
    public async Task<EnRepositoryResults> RemovePermissionAsync(
        Guid roleId, Guid permissionId, CancellationToken cancellationToken = default)
    {
        var role = await _context.roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role is null)
            return EnRepositoryResults.NotFound;

        role.RemovePermission(permissionId);

        var result = await _context.SaveChangesAsync(cancellationToken);

        return RepositoryResults.ReturnResult(result);
    }
}
