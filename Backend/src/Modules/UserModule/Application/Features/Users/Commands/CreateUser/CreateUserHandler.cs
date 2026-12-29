using Ardalis.Result;
using Mediator;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Identity;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Commands.CreateUser;

public class CreateUserHandler(IIdentityService identityService)
    : IRequestHandler<CreateUserCommand, Result>
{
    public async ValueTask<Result> Handle(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.CreateUserRequestDto;
        User user = UserMapper.ToUserEntity(dto);
        return await identityService.CreateAsync(user, dto.Password, cancellationToken);
    }
}
