using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.Authentication.Queries.GetCurrentUser;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Authentication.Queries.GetCurrentUser;

public class GetCurrentUserHandler(
    ICurrentUserService currentUser,
    IUserRepository userRepository) : IRequestHandler<GetCurrentUserQuery, Result<GetCurrentUserResponseDto>>
{
    public async ValueTask<Result<GetCurrentUserResponseDto>> Handle(
        GetCurrentUserQuery query,
        CancellationToken cancellationToken)
    {
        string? userId = currentUser.UserId;

        if (string.IsNullOrWhiteSpace(userId))
            return Result.Unauthorized("User is not authenticated.");

        var user = await userRepository.GetByIdAsync(userId, cancellationToken);

        if (user is null)
            return Result.NotFound("User not found.");

        var response = new GetCurrentUserResponseDto(
            user.Id, user.FirstName, user.LastName, user.Email!, user.UserName!);

        return Result.Success(response);
    }
}
