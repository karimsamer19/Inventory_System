using Ardalis.Result;
using BuildingBlocks.Application.Authorization;
using Mediator;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

namespace UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;

public class AddPermissionsToRoleHandler(
    IRoleRepository roleRepository,
    IEnumerable<IPermissionProvider> permissionProviders,
    ICommitChanges commitChanges) : IRequestHandler<AddPermissionsToRoleCommand, Result>
{
    public async ValueTask<Result> Handle(
        AddPermissionsToRoleCommand command,
        CancellationToken cancellationToken)
    {
        var role = await roleRepository.GetAsync(command.RoleId, cancellationToken);

        if (role is null)
            return Result.NotFound("Role not found.");

        var permissions = command.Permissions;

        if (permissions.Count == 0)
            return Result.Invalid(new ValidationError(nameof(command.Permissions), "At least one permission must be provided."));

        if (permissions.Distinct(StringComparer.Ordinal).Count() != permissions.Count)
            return Result.Conflict("Duplicate permission names are not allowed.");

        var allPermissions = permissionProviders
            .SelectMany(p => p.Permissions)
            .ToHashSet(StringComparer.Ordinal);

        var errors = new List<ValidationError>();

        foreach (var permission in permissions)
        {
            if (string.IsNullOrWhiteSpace(permission) || !allPermissions.Contains(permission))
            {
                errors.Add(new ValidationError(nameof(command.Permissions), $"Unknown permission '{permission}'."));
                continue;
            }

            if (role.Permissions.Contains(permission, StringComparer.Ordinal))
            {
                errors.Add(new ValidationError(nameof(command.Permissions), $"Permission '{permission}' is already assigned to this role."));
            }
        }

        if (errors.Count > 0)
            return Result.Invalid(errors);

        foreach (var permission in permissions)
            role.AddPermission(permission);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
