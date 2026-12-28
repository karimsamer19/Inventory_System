using BuildingBlocks.Application.Authorization;

namespace UserModule.Application.Authorization;

public static class UserPermissions
{
    public const string UsersView = "user.view";
    public const string UsersCreate = "user.create";
    public const string UsersUpdate = "user.update";
    public const string UsersDelete = "user.delete";

    public const string RolesView = "role.view";
    public const string RolesCreate = "role.create";
    public const string RolesUpdate = "role.update";
    public const string RolesDelete = "role.delete";
    public const string RolesManagePermissions = "role.manage_permissions";

    public const string PermissionsView = "permission.view";

    public static IReadOnlyCollection<string> All { get; } = new[]
    {
        UsersView,
        UsersCreate,
        UsersUpdate,
        UsersDelete,
        RolesView,
        RolesCreate,
        RolesUpdate,
        RolesDelete,
        RolesManagePermissions,
        PermissionsView,
    };
}

public sealed class UserPermissionProvider : IPermissionProvider
{
    public IReadOnlyCollection<string> Permissions => UserPermissions.All;
}
