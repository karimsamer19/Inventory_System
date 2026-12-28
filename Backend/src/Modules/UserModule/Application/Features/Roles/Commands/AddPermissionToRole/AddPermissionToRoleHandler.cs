using Ardalis.Result;
using BuildingBlocks.Application.Authorization;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

namespace UserModule.Application.Features.Roles.Commands.AddPermissionToRole;

public class AddPermissionToRoleHandler(
    IRoleRepository roleRepository,
    IEnumerable<IPermissionProvider> permissionProviders,
    ICommitChanges commitChanges) : IRequestHandler<AddPermissionToRoleCommand, Result>
{
    public async ValueTask<Result> Handle(AddPermissionToRoleCommand command, CancellationToken cancellationToken)
    {
        AddPermissionToRoleDto dto = command.dto;
        var role = await roleRepository.GetAsync(dto.RoleId, cancellationToken);

        if (role is null)
            return Result.NotFound("Role not found.");

        var allPermissions = permissionProviders
            .SelectMany(p => p.Permissions)
            .ToHashSet(StringComparer.Ordinal);

        if (string.IsNullOrWhiteSpace(dto.Permission) || !allPermissions.Contains(dto.Permission))
            return Result.Invalid(new ValidationError(nameof(dto.Permission), $"Unknown permission '{dto.Permission}'."));

        if (role.Permissions.Contains(dto.Permission, StringComparer.Ordinal))
            return Result.Conflict("This permission is already assigned to the role.");

        role.AddPermission(dto.Permission);
        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
