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

    public async Task<OpreationResult> CreateAsync(Role role, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(role);

        await _context.roles.AddAsync(role, cancellationToken);
        var result = await _context.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
    public async Task<OpreationResult> UpdateAsync(Role role, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(role);

        var result = await _context.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
    public async Task<OpreationResult> UpdateStatusAsync(Guid roleId, RoleStatus status, CancellationToken cancellationToken = default)
    {
        var role = await _context.roles.FindAsync([roleId], cancellationToken);

        if (role == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role Not Found"]);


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

        return OpreationResult.ReturnResult(result);
    }
    public async Task<OpreationResult> DeleteAsync(Role role, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(role);

        _context.roles.Remove(role);

        var result = await _context.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }

    public async Task<OpreationResult> AddPermissionAsync(
        Guid roleId, Guid permissionId, CancellationToken cancellationToken = default)
    {
        var role = await _context.roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role Not Found"]);

        role.AddPermission(permissionId);

        var result = await _context.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
    public async Task<OpreationResult> RemovePermissionAsync(
        Guid roleId, Guid permissionId, CancellationToken cancellationToken = default)
    {
        var role = await _context.roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role Not Found"]);

        role.RemovePermission(permissionId);

        var result = await _context.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
}