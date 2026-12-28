using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Commands.RemovePermissionToRole;

public class RemovePermissionToRoleHandler(
    IRoleRepository roleRepository,
    ICommitChanges commitChanges) : IRequestHandler<RemovePermissionToRoleCommand, Result>
{
    public async ValueTask<Result> Handle(RemovePermissionToRoleCommand command, CancellationToken cancellationToken)
    {
        RemovePermissionToRoleDto dto = command.Dto;
        Role? role = await roleRepository.GetAsync(dto.RoleId, cancellationToken);

        if (role is null)
            return Result.NotFound("Role not found.");

        if (string.IsNullOrWhiteSpace(dto.Permission) ||
            !role.Permissions.Contains(dto.Permission, StringComparer.Ordinal))
            return Result.Conflict("This permission is not assigned to the role.");

        role.RemovePermission(dto.Permission);
        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
