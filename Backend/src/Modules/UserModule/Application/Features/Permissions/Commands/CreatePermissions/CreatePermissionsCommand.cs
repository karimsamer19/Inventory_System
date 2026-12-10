using System;
using UserModule.Application.DTOs.PermissionDTOs.Commands;

namespace UserModule.Application.Features.Permissions.Commands.CreatePermissions;

public record CreatePermissionsCommand(ICollection<CreatePermissionDto> Dtos);