using BuildingBlocks.Application.Authorization;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

namespace UserModule.Application.Features.Roles.Commands.AddPermissionToRole;

public class AddPermissionToRoleHandler(
    IRoleRepository roleRepository,
    IEnumerable<IPermissionProvider> permissionProviders,
    ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(AddPermissionToRoleCommand command, CancellationToken cancellationToken)
    {
        AddPermissionToRoleDto dto = command.dto;
        var role = await roleRepository.GetAsync(dto.RoleId, cancellationToken);

        if (role is null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role not found."]);

        var allPermissions = permissionProviders
            .SelectMany(p => p.Permissions)
            .ToHashSet(StringComparer.Ordinal);

        if (string.IsNullOrWhiteSpace(dto.Permission) || !allPermissions.Contains(dto.Permission))
            return OpreationResult.Failure(
                EnOpreationResults.Failed,
                [$"Unknown permission '{dto.Permission}'."]);

        if (role.Permissions.Contains(dto.Permission, StringComparer.Ordinal))
            return OpreationResult.Failure(
                EnOpreationResults.Conflict, ["This permission is already assigned to the role."]);

        role.AddPermission(dto.Permission);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);

        return OpreationResult.ReturnResult(result);
    }
}
