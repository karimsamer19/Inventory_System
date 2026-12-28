using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Commands;

namespace UserModule.Application.Features.Roles.Commands.UpdateRole;

public record UpdateRoleCommand(Guid RoleId, UpdateRoleDto dto) : IRequest<Result>;
