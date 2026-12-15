using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

namespace UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;

public class AddPermissionsToRoleHandler(
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository,
    ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(
        AddPermissionsToRoleCommand command,
        CancellationToken cancellationToken)
    {
        var role = await roleRepository.GetAsync(
            command.RoleId, cancellationToken);

        if (role is null)
            return OpreationResult.Failure(
                EnOpreationResults.NotFound,
                ["Role not found."]);

        var permissionIds = command.PermissionsId;

        if (permissionIds.Count == 0)
            return OpreationResult.Failure(
                EnOpreationResults.Failed,
                ["At least one permission must be provided."]);

        if (permissionIds.Distinct().Count() != permissionIds.Count)
            return OpreationResult.Failure(
                EnOpreationResults.Conflict,
                ["Duplicate permission IDs are not allowed."]);

        var errors = new List<string>();

        foreach (var permissionId in permissionIds)
        {
            if (!await permissionRepository.ExistsByIdAsync(
                permissionId, cancellationToken))
            {
                errors.Add($"Permission with ID '{permissionId}' was not found.");
                continue;
            }

            if (role.RolePermissions.Any(
                rp => rp.PermissionId == permissionId))
            {
                errors.Add(
                    $"Permission '{permissionId}' is already assigned to this role.");
            }
        }

        if (errors.Count > 0)
            return OpreationResult.Failure(
                EnOpreationResults.Failed, errors);

        foreach (var permissionId in permissionIds)
            role.AddPermission(permissionId);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
}