namespace UserModule.Application.DTOs.RoleDTOs.Commands;

public record class AddPermissionToRoleDto(Guid RoleId, Guid PermissionId);
