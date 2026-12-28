using Ardalis.Result;
using FluentValidation;
using Mediator;
using UserModule.Application.DTOs.Authentication.Commands.TokenRefresh;
using UserModule.Application.DTOs.Authentication.Tokens;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Configuration;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;
using UserModule.Application.Interfaces.Security;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Authentication.Commands.TokenRefresh;

public class RefreshTokenHandler(
    IUserRepository userRepository,
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository,
    IValidator<RefreshTokenCommand> validator,
    ITokenSettings tokenSettings,
    ICommitChanges commitChanges,
    ICurrentUserService currentUser) : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponseDto>>
{
    public async ValueTask<Result<RefreshTokenResponseDto>> Handle(
        RefreshTokenCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            return Result.Invalid(
                validationResult.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage)).ToList());

        RefreshTokenDto refreshTokenDto = command.refreshTokenDto;

        string hashedRF = tokenService.HashRefreshToken(refreshTokenDto.RefreshToken);
        RefreshToken? token = await refreshTokenRepository.FindByHashAsync(hashedRF, cancellationToken);

        if (token == null)
            return Result.NotFound("Refresh Token Not Found");

        if (token.IsRevoked)
            return Result.Error("Refresh Token is revoked you cannot refresh the token");

        if (token.IsExpired)
            return Result.Error("Refresh Token has expired.");

        var user = await userRepository.GetByIdAsync(token.UserId, cancellationToken);

        if (user is null)
            return Result.NotFound("User Not Found");

        if (!user.IsActive)
            return Result.Error("User does not Have any permission to enter. please contact to Admin :)");

        string refreshTokenRaw = tokenService.GenerateRefreshToken();
        string refreshTokenHash = tokenService.HashRefreshToken(refreshTokenRaw);

        DateTime refreshExpiresAt = DateTime.UtcNow.AddDays(tokenSettings.RefreshTokenExpirationDays);
        RefreshToken refreshToken = TokenMapper.ToRefreshToken(refreshTokenHash, user.Id, refreshExpiresAt);

        token.ReplaceWith(refreshToken);

        AccessTokenUserDto userDto = UserMapper.ToAccessTokenUserDto(user);
        string accessToken = tokenService.GenerateAccessToken(userDto);
        DateTime accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(tokenSettings.AccessTokenExpirationMinutes);

        await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await commitChanges.SaveChangesAsync(cancellationToken);

        var response = new RefreshTokenResponseDto(accessToken, refreshTokenRaw, accessTokenExpiresAt, refreshExpiresAt);
        return Result.Success(response);
    }
}
