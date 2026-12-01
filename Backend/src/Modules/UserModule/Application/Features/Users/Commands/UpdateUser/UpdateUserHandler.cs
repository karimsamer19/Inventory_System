using UserModule.Application.Common.Results;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserHandler(IIdentityService IdentityService, IUserRepository Repository)
{
    public async Task<IdentityOperationResult> Handle(
        UpdateUserCommand command,CancellationToken cancellationToken = default)
    {
        var user = await Repository.GetByIdAsync(command.UserId,cancellationToken);

        if (user is null)
            return IdentityOperationResult.Failure(["User not found."]);
        return await IdentityService.UpdateAsync(user,cancellationToken);
    }
}
