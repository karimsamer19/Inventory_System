using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserHandler(IIdentityService IdentityService, IUserRepository Repository)
{
    public async Task<OpreationResult> Handle(
        UpdateUserCommand command, CancellationToken cancellationToken = default)
    {
        User? user = await Repository.GetByIdAsync(command.UserId, cancellationToken);

        if (user is null)
            return OpreationResult.Failure(EnOpreationResults.NotFound, ["User not found."]);

        var dto = command.UpdateUserDto;

        if (dto.FirstName is not null)
            user.UpdateFirstName(dto.FirstName);

        if (dto.LastName is not null)
            user.UpdateLastName(dto.LastName);

        if (dto.DateOfBirth.HasValue)
            user.UpdateBirthday(dto.DateOfBirth.Value);

        if (dto.Address is not null)
            user.UpdateAddress(dto.Address);

        return await IdentityService.UpdateAsync(user, cancellationToken);
    }
}
