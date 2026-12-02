using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Commands.DeleteUser;

public class DeleteUserHandler(IIdentityService IdentityService, IUserRepository Repository)
{
    public async Task<OpreationResult> Handle(
        DeleteUserCommand command, CancellationToken cancellationToken = default)
    {
        var User = await Repository.GetByIdAsync(command.userId, cancellationToken);

        if (User is null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["User not found."]);

        return await IdentityService.DeleteAsync(User, cancellationToken);
    }
}
