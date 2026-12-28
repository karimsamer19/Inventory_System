using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.RemovePermissionToRole;

public class RemovePermissionToRoleHandler(
    IRoleRepository roleRepository,
    ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(RemovePermissionToRoleCommand command, CancellationToken cancellationToken)
    {
        RemovePermissionToRoleDto dto = command.Dto;
        Role? role = await roleRepository.GetAsync(dto.RoleId, cancellationToken);

        if (role is null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role not found."]);

        if (string.IsNullOrWhiteSpace(dto.Permission) ||
            !role.Permissions.Contains(dto.Permission, StringComparer.Ordinal))
            return OpreationResult.Failure(
                EnOpreationResults.Conflict, ["This permission is not assigned to the role."]);

        role.RemovePermission(dto.Permission);

        var result = await commitChanges.SaveChangesAsync(cancellationToken);
        return OpreationResult.ReturnResult(result);
    }
}
