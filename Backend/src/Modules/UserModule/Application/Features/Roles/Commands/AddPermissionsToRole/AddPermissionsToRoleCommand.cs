namespace UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;

public record AddPermissionsToRoleCommand(Guid RoleId, ICollection<string> Permissions);
