using System;

namespace api.Authorization;

public static partial class PermissionNames
{
    public static class Users
    {
        public const string View = "Users.View";
        public const string Create = "Users.Create";
        public const string Update = "Users.Update";
        public const string Delete = "Users.Delete";
    }
    public static class Roles
    {
        public const string View = "Roles.View";
        public const string Create = "Roles.Create";
        public const string Update = "Roles.Update";
        public const string Delete = "Roles.Delete";
        public const string ManagePermissions = "Roles.ManagePermissions";
    }
    public static class Permissions
    {
        public const string View = "Permissions.View";
        public const string Create = "Permissions.Create";
        public const string Update = "Permissions.Update";
        public const string Delete = "Permissions.Delete";
    }
}