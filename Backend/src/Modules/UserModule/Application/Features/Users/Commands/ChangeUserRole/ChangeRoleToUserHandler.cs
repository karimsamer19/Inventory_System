using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Commands.ChangeUserRole;

public class ChangeUserRoleHandler(IUserRepository userRepository, IRoleRepository roleRepository, ICommitChanges commitChanges)
{
    public async Task<OpreationResult> Handle(string userId,
        ChangeUserRoleCommand command, CancellationToken cancellationToken = default)
    {
        //  Todo_IsCurrentUser_HasPermission_ToChangeTheRole

        // Todo

        ChangeUserRoleDto dto = command.Dto;
        // Find The User
        User? user = await userRepository.GetByIdAsync(userId, cancellationToken);

        // Check the user
        if (user == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["User Not Found"]);

        if (!user.IsActive)
            return OpreationResult.Failure(EnOpreationResults.Failed, ["User Not Active", "Please contact the admin"]);
        // Find The Role
        Role? role = await roleRepository.GetAsync(dto.RoleId, cancellationToken);

        if (role == null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["Role Not Found"]);

        if (!role.IsActive)
            return OpreationResult.Failure(EnOpreationResults.Failed, ["Role Not Active", "Please contact the admin"]);

        if (user.RoleId == role.Id)
            return OpreationResult.Success();

        // Update The Role
        user.UpdateRole(role.Id);
        int result = await commitChanges.SaveChangesAsync(cancellationToken);

        // Return The Result
        return OpreationResult.ReturnResult(result);
    }
}
