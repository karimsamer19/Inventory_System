using System;
using UserModule.Application.DTOs.RoleDTOs.Commands;

namespace UserModule.Application.Features.Roles.Commands.CreateRole;

public record CreateRoleCommand(CreateRoleDto dto);