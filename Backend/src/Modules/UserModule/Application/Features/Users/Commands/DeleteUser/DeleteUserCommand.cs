using Ardalis.Result;
using Mediator;

namespace UserModule.Application.Features.Users.Commands.DeleteUser;

public record class DeleteUserCommand(string userId) : IRequest<Result>;
