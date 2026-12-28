namespace UserModule.Application.DTOs.RoleDTOs.Commands;

public record RemovePermissionToRoleDto(
    Guid RoleId,
    string Permission
);
