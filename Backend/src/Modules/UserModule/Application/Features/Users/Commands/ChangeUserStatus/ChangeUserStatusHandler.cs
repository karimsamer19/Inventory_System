using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Commands.ChangeUserStatus;

public class ChangeUserStatusHandler(IUserRepository userRepository, ICommitChanges commitChanges)
    : IRequestHandler<ChangeUserStatusCommand, Result>
{
    public async ValueTask<Result> Handle(
        ChangeUserStatusCommand command, CancellationToken cancellationToken)
    {
        ChangeUserStatusDto dto = command.Dto;
        // Find The User
        User? user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

        // Check the user
        if (user == null)
            return Result.NotFound("User Not Found");

        // Check Status
        if (!Enum.IsDefined(dto.Status))
            return Result.Invalid(new ValidationError(nameof(dto.Status), "Invalid User Status"));

        if (user.Status == dto.Status)
            return Result.Success();

        // Update The Role
        user.UpdateStatus(dto.Status);
        int result = await commitChanges.SaveChangesAsync(cancellationToken);

        // Return The Result
        return result > 0
            ? Result.Success()
            : Result.Error("Failed to update user status.");
    }
}
