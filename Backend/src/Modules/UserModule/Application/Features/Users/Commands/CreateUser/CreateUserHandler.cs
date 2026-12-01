using UserModule.Application.Common.Mappings;
using UserModule.Application.Common.Results;
using UserModule.Application.Interfaces.Identity;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Commands.CreateUser;

public class CreateUserHandler(IIdentityService identityService)
{
    public async Task<IdentityOperationResult> Handle(
        CreateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        User user = UserMapper.ToUserEntity(command.CreateUserRequestDto);
        return await identityService.CreateAsync(user,command.Password,cancellationToken);
    }
}