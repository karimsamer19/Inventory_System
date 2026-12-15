using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.RemovePermissionToRole;

public class RemovePermissionToRoleHandler
    (IRoleRepository roleRepository, IPermissionRepository permissionRepository, ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(RemovePermissionToRoleCommand command, CancellationToken cancellationToken)
    {
        RemovePermissionToRoleDto dto = command.Dto;
        Role? role = await roleRepository.GetAsync(dto.RoleId, cancellationToken);

        if (role is null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role not found."]);

        if (!await permissionRepository.ExistsByIdAsync(dto.PermissionId, cancellationToken))
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Permission not found."]);

        if (!role.RolePermissions.Any(rolePermission => rolePermission.PermissionId == dto.PermissionId))
            return OpreationResult.Failure(
                EnOpreationResults.Conflict, ["This permission is not assigned to the role."]);

        role.RemovePermission(dto.PermissionId);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);
        return OpreationResult.ReturnResult(result);
    }
}
