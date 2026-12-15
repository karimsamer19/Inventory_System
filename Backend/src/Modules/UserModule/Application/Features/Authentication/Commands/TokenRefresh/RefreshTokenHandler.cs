using FluentValidation;
using UserModule.Application.Common.Errors;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.Authentication.Commands.TokenRefresh;
using UserModule.Application.DTOs.Authentication.Tokens;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Configuration;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Security;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Authentication.Commands.TokenRefresh;

public class RefreshTokenHandler
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IValidator<RefreshTokenCommand> _validator;
    private readonly ITokenSettings _tokenSettings;
    private readonly ICommitChanges _commitChanges;

    public RefreshTokenHandler(IUserRepository userRepository, ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepository, IValidator<RefreshTokenCommand> validator,
        ITokenSettings tokenSettings, ICommitChanges commitChanges, ICurrentUserService currentUser
        )
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _validator = validator;
        _tokenSettings = tokenSettings;
        _commitChanges = commitChanges;
    }


    public async Task<OpreationResult<RefreshTokenResponseDto>> Handle(RefreshTokenCommand command, CancellationToken cancellationToken = default)
    {
        // Validate Inputs
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            return ShowErrors.Show<RefreshTokenResponseDto>(validationResult);

        RefreshTokenDto refreshTokenDto = command.refreshTokenDto;

        // Find Refresh Token
        string hashedRF = _tokenService.HashRefreshToken(refreshTokenDto.RefreshToken);
        RefreshToken? token = await _refreshTokenRepository.FindByHashAsync(hashedRF);

        if (token == null)
            return OpreationResult<RefreshTokenResponseDto>.Failure(EnOpreationResults.NotFound, ["Refresh Token Not Found"]);

        // validation the token
        if (token.IsRevoked)
            return OpreationResult<RefreshTokenResponseDto>.Failure(
                EnOpreationResults.Failed, ["Refresh Token is revoked you cannot refresh the token"]);
        if (token.IsExpired)
            return OpreationResult<RefreshTokenResponseDto>.Failure(
                EnOpreationResults.Failed, ["Refresh Token has expired."]);

        // Check the user
        var user = await _userRepository.GetByIdAsync(token.UserId, cancellationToken);

        if (user is null)
            return OpreationResult<RefreshTokenResponseDto>.Failure(
                EnOpreationResults.NotFound, ["User Not Found"]);

        if (!user.IsActive)
        {
            return OpreationResult<RefreshTokenResponseDto>.Failure(
                EnOpreationResults.Failed, ["User does not Have any permission to enter", "please contact to Admin :)"]);
        }
        // Generate New Token
        string refreshTokenRaw = _tokenService.GenerateRefreshToken();
        string refreshTokenHash = _tokenService.HashRefreshToken(refreshTokenRaw);

        DateTime refreshExpiresAt = DateTime.UtcNow.AddDays(_tokenSettings.RefreshTokenExpirationDays);
        RefreshToken refreshToken = TokenMapper.ToRefreshToken(refreshTokenHash, user.Id, refreshExpiresAt);

        // Replace Token
        token.ReplaceWith(refreshToken);

        // Generate Access Token
        AccessTokenUserDto userDto = UserMapper.ToAccessTokenUserDto(user);
        string accessToken = _tokenService.GenerateAccessToken(userDto);
        DateTime accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_tokenSettings.AccessTokenExpirationMinutes);

        // Add Refresh Token to DB 
        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        // Save Changes
        await _commitChanges.SaveChangesAsync(cancellationToken);

        // Return Result
        var response = new RefreshTokenResponseDto(accessToken, refreshTokenRaw, accessTokenExpiresAt, refreshExpiresAt);
        return OpreationResult<RefreshTokenResponseDto>.Success(response);
    }
}