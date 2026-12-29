using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Commands;

namespace UserModule.Application.Features.Users.Commands.ChangeUserRole;

public record ChangeUserRoleCommand(string UserId, ChangeUserRoleDto Dto) : IRequest<Result>;
