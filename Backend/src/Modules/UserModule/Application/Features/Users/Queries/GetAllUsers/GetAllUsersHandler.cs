using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Queries;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Queries.GetAllUsers;

public class GetAllUsersHandler(IUserRepository Repository)
    : IRequestHandler<GetAllUsersQuery, Result<IReadOnlyList<UserResponseDto>>>
{
    public async ValueTask<Result<IReadOnlyList<UserResponseDto>>> Handle(
        GetAllUsersQuery query,
        CancellationToken cancellationToken)
    {
        var users = await Repository.GetAllAsync(cancellationToken);
        return Result.Success(UserMapper.ToResponseDtoList(users));
    }
}
