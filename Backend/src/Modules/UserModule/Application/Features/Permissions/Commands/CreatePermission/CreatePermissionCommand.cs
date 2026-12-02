using System;
using UserModule.Application.DTOs.PermissionDTOs.Commands;

namespace UserModule.Application.Features.Permissions.Commands.CreatePermission;

public record CreatePermissionCommand(CreatePermissionDto dto);
