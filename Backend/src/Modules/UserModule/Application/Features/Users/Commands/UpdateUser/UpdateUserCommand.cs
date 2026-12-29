using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Commands;

namespace UserModule.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand(string UserId, UpdateUserDto UpdateUserDto) : IRequest<Result>;
