using Ardalis.Result;
using Mediator;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Commands.DeleteUser;

public class DeleteUserHandler(IIdentityService IdentityService, IUserRepository Repository)
    : IRequestHandler<DeleteUserCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeleteUserCommand command, CancellationToken cancellationToken)
    {
        var User = await Repository.GetByIdAsync(command.userId, cancellationToken);

        if (User is null)
            return Result.NotFound("User not found.");

        return await IdentityService.DeleteAsync(User, cancellationToken);
    }
}
