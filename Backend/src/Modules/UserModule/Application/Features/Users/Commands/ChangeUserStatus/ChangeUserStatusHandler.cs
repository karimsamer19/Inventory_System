using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Commands.ChangeUserStatus;

public class ChangeUserStatusHandler(IUserRepository userRepository, ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(string userId,
        ChangeUserStatusCommand command, CancellationToken cancellationToken = default)
    {
        //   Todo_IsCurrentUser_HasPermission_ToChangeTheRole soon......

        ChangeUserStatusDto dto = command.Dto;
        // Find The User
        User? user = await userRepository.GetByIdAsync(userId, cancellationToken);

        // Check the user
        if (user == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["User Not Found"]);

        // Check Status
        if (!Enum.IsDefined(dto.Status))
            return OpreationResult.Failure(EnOpreationResults.Failed, ["Invalid User Status"]);

        if (user.Status == dto.Status)
            return OpreationResult.Success();

        // Update The Role
        user.UpdateStatus(dto.Status);
        int result = await commitChanges.SaveChangesAsync(cancellationToken);

        // Return The Result
        return OpreationResult.ReturnResult(result);
    }
}
