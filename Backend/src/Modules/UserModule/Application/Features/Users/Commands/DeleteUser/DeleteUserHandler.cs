using UserModule.Application.Common.Results;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Commands.DeleteUser;

public class DeleteUserHandler(IIdentityService IdentityService, IUserRepository Repository)
{
    public async Task<IdentityOperationResult> Handle(
        DeleteUserCommand command, CancellationToken cancellationToken = default)
    {
        var user = await Repository.GetByIdAsync(command.userId, cancellationToken);

        if (user is null)
            return IdentityOperationResult.Failure(["User not found."]);

        return await IdentityService.DeleteAsync(user, cancellationToken);
    }
}
