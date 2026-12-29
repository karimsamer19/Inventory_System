using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Commands.ChangeUserRole;

public class ChangeUserRoleHandler(IUserRepository userRepository, IRoleRepository roleRepository, ICommitChanges commitChanges)
    : IRequestHandler<ChangeUserRoleCommand, Result>
{
    public async ValueTask<Result> Handle(
        ChangeUserRoleCommand command, CancellationToken cancellationToken)
    {
        ChangeUserRoleDto dto = command.Dto;
        // Find The User
        User? user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

        // Check the user
        if (user == null)
            return Result.NotFound("User Not Found");

        if (!user.IsActive)
            return Result.Conflict("User Not Active", "Please contact the admin");
        // Find The Role
        Role? role = await roleRepository.GetAsync(dto.RoleId, cancellationToken);

        if (role == null)
            return Result.NotFound("Role Not Found");

        if (!role.IsActive)
            return Result.Conflict("Role Not Active", "Please contact the admin");

        if (user.RoleId == role.Id)
            return Result.Success();

        // Update The Role
        user.UpdateRole(role.Id);
        int result = await commitChanges.SaveChangesAsync(cancellationToken);

        // Return The Result
        return result > 0
            ? Result.Success()
            : Result.Error("Failed to update user role.");
    }
}
