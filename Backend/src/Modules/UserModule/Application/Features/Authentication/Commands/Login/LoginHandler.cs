using Ardalis.Result;
using FluentValidation;
using Mediator;
using UserModule.Application.DTOs.Authentication.Commands.Login;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Configuration;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;
using UserModule.Application.Interfaces.Security;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Application.Features.Authentication.Commands.Login;

public class LoginHandler(
    IIdentityService identityService,
    IUserRepository userRepository,
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository,
    IValidator<LoginCommand> validator,
    ITokenSettings tokenSettings,
    ICommitChanges commitChanges) : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
{
    public async ValueTask<Result<LoginResponseDto>> Handle(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.Dto;
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            return Result.Invalid(
                validationResult.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage)).ToList());

        User? user = await userRepository.FindByIdentifierAsync(dto.Identifier, cancellationToken);

        if (user == null)
            return Result.NotFound("Invalid username/email or password.");

        if (!await identityService.CheckPasswordAsync(user, dto.Password))
            return Result.Error("Invalid username/email or password.");

        if (user.Status != UserStatus.Active)
            return Result.Error("Your account is locked. please contact Admin");

        string refreshTokenRaw = tokenService.GenerateRefreshToken();
        string refreshTokenHash = tokenService.HashRefreshToken(refreshTokenRaw);
        DateTime refreshExpiresAt = DateTime.UtcNow.AddDays(tokenSettings.RefreshTokenExpirationDays);
        RefreshToken refreshToken = TokenMapper.ToRefreshToken(refreshTokenHash, user.Id, refreshExpiresAt);

        await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await commitChanges.SaveChangesAsync(cancellationToken);

        string accessToken = tokenService.GenerateAccessToken(UserMapper.ToAccessTokenUserDto(user));
        DateTime accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(tokenSettings.AccessTokenExpirationMinutes);
        var response = new LoginResponseDto(accessToken, accessTokenExpiresAt, refreshTokenRaw);

        return Result.Success(response);
    }
}
