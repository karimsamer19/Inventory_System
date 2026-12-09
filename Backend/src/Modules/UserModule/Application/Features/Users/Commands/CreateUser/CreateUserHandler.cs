using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Identity;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Commands.CreateUser;

public class CreateUserHandler(IIdentityService identityService)
{
    public async Task<OpreationResult> Handle(
        CreateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.CreateUserRequestDto.Password;
        User User = UserMapper.ToUserEntity(command.CreateUserRequestDto);
        return await identityService.CreateAsync(User, dto, cancellationToken);
    }
}