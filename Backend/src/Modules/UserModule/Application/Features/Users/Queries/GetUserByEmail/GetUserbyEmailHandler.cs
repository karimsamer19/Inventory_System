using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Queries;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Queries.GetUserByEmail;

public class GetUserbyEmailHandler(IUserRepository Repository)
    : IRequestHandler<GetUserByEmailQuery, Result<UserDetailsDto>>
{
    public async ValueTask<Result<UserDetailsDto>> Handle(
        GetUserByEmailQuery query, CancellationToken cancellationToken)
    {
        User? user = await Repository.GetByEmailAsync(query.Email, cancellationToken);

        if (user == null)
            return Result.NotFound("User Not Found");

        return Result.Success(UserMapper.ToDetailsDto(user));
    }
}
