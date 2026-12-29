using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Commands;

namespace UserModule.Application.Features.Users.Commands.ChangeUserStatus;

public record ChangeUserStatusCommand(string UserId, ChangeUserStatusDto Dto) : IRequest<Result>;
