using UserModule.Application.DTOs.UserDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Queries.GetAllUsers;

public class GetAllUsersHandler(IUserRepository Repository)
{
    public async Task<IReadOnlyList<UserResponseDto>> Handle(CancellationToken cancellationToken)
    {
        var users = await Repository.GetAllAsync(cancellationToken);
        return UserMapper.ToResponseDtoList(users);
    }
}
