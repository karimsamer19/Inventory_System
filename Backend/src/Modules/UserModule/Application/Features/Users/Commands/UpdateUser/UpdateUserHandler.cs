using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserHandler(IIdentityService IdentityService, IUserRepository Repository)
{
    public async Task<OpreationResult> Handle(
        UpdateUserCommand command, CancellationToken cancellationToken = default)
    {
        var user = await Repository.GetByIdAsync(command.UserId, cancellationToken);

        if (user is null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["User not found."]);

        
        return await IdentityService.UpdateAsync(user, cancellationToken);
    }
}
