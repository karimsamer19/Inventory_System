using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.Authentication.Queries.GetCurrentUser;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Authentication.Queries.GetCurrentUser;

public class GetCurrentUserHandler(ICurrentUserService currentUser, IUserRepository userRepository)
{
    public async Task<OpreationResult<GetCurrentUserResponseDto>> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken = default)
    {
        // Get Current User ID
        string? userId = currentUser.UserId;

        if (string.IsNullOrWhiteSpace(userId))
        {
            return OpreationResult<GetCurrentUserResponseDto>.Failure(
                EnOpreationResults.Failed,
                ["User is not authenticated."]);
        }

        // Find User
        var user = await userRepository.GetByIdAsync(
            userId, cancellationToken);

        if (user is null)
        {
            return OpreationResult<GetCurrentUserResponseDto>.Failure(
                EnOpreationResults.NotFound, ["User not found."]);
        }

        // Map Response
        var response = new GetCurrentUserResponseDto(
            user.Id, user.FirstName, user.LastName, user.Email!, user.UserName!
        );

        return OpreationResult<GetCurrentUserResponseDto>.Success(response);
    }
}