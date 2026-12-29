using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Queries;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Users.Queries.GetUserById;

public class GetUserByIdHandler(IUserRepository Repository)
    : IRequestHandler<GetUserByIdQuery, Result<UserDetailsDto>>
{
    public async ValueTask<Result<UserDetailsDto>> Handle(
        GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        User? user = await Repository.GetByIdAsync(query.Id, cancellationToken);

        if (user == null)
            return Result.NotFound("User Not Found");

        return Result.Success(UserMapper.ToDetailsDto(user));
    }
}
