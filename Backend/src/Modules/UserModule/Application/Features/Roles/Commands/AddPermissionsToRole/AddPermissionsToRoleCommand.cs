using Ardalis.Result;
using Mediator;

namespace UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;

public record AddPermissionsToRoleCommand(Guid RoleId, ICollection<string> Permissions) : IRequest<Result>;
