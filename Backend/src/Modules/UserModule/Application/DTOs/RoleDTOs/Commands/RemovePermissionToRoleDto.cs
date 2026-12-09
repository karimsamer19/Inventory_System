using System;

namespace UserModule.Application.DTOs.RoleDTOs.Commands;

public record class RemovePermissionToRoleDto(Guid RoleId, Guid PermissionId);
