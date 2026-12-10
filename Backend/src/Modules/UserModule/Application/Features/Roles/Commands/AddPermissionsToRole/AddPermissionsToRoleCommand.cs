using System;
using UserModule.Application.DTOs.RoleDTOs.Commands;

namespace UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;

public record AddPermissionsToRoleCommand(Guid RoleId, ICollection<Guid> PermissionsId);