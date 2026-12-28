using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Commands;

namespace UserModule.Application.Features.Roles.Commands.RemovePermissionToRole;

public record RemovePermissionToRoleCommand(RemovePermissionToRoleDto Dto) : IRequest<Result>;
