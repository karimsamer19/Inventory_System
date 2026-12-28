using BuildingBlocks.Application.Authorization;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

namespace UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;

public class AddPermissionsToRoleHandler(
    IRoleRepository roleRepository,
    IEnumerable<IPermissionProvider> permissionProviders,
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

        var permissions = command.Permissions;

        if (permissions.Count == 0)
            return OpreationResult.Failure(
                EnOpreationResults.Failed,
                ["At least one permission must be provided."]);

        if (permissions.Distinct(StringComparer.Ordinal).Count() != permissions.Count)
            return OpreationResult.Failure(
                EnOpreationResults.Conflict,["Duplicate permission names are not allowed."]);

        var allPermissions = permissionProviders
            .SelectMany(p => p.Permissions)
            .ToHashSet(StringComparer.Ordinal);

        var errors = new List<string>();

        foreach (var permission in permissions)
        {
            if (string.IsNullOrWhiteSpace(permission) || !allPermissions.Contains(permission))
            {
                errors.Add($"Unknown permission '{permission}'.");
                continue;
            }

            if (role.Permissions.Contains(permission, StringComparer.Ordinal))
            {
                errors.Add($"Permission '{permission}' is already assigned to this role.");
            }
        }

        if (errors.Count > 0)
            return OpreationResult.Failure(
                EnOpreationResults.Failed, errors);

        foreach (var permission in permissions)
            role.AddPermission(permission);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
}
