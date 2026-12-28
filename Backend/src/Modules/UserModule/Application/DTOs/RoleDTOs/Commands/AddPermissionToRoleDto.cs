namespace UserModule.Application.DTOs.RoleDTOs.Commands;

public record AddPermissionToRoleDto(
    Guid RoleId,
    string Permission
);
