using Ardalis.Result;
using Mediator;

namespace UserModule.Application.Features.Roles.Commands.DeleteRole;

public record DeleteRoleCommand(Guid roleId) : IRequest<Result>;
