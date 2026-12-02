using System;
using UserModule.Application.DTOs.PermissionDTOs.Commands;

namespace UserModule.Application.Features.Permissions.Commands.UpdatePermission;

public record UpdatePermissionCommand(UpdatePermissionDto dto);
