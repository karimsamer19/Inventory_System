using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Commands;

namespace UserModule.Application.Features.Roles.Commands.AddPermissionToRole;

public record AddPermissionToRoleCommand(AddPermissionToRoleDto dto) : IRequest<Result>;
