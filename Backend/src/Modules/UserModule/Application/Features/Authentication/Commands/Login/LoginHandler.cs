using FluentValidation;
using UserModule.Application.Common.Errors;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.Authentication.Commands.Login;
using UserModule.Application.DTOs.Authentication.Tokens;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Configuration;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Security;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Application.Features.Authentication.Commands.Login;

public class LoginHandler
{
    private readonly IIdentityService _identityService;
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IValidator<LoginCommand> _validator;
    private readonly ITokenSettings _tokenSettings;
    private readonly ICommitChanges _commitChanges;

    public LoginHandler(
        IIdentityService identityService, IUserRepository userRepository, ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepository, IValidator<LoginCommand> validator,
        ITokenSettings tokenSettings, ICommitChanges commitChanges
        )
    {
        _identityService = identityService;
        _userRepository = userRepository;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _validator = validator;
        _tokenSettings = tokenSettings;
        _commitChanges = commitChanges;
    }

    public async Task<OpreationResult<LoginResponseDto>> Handle(LoginCommand command, CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);

        // Validate Command
        if (!validationResult.IsValid)
            return ShowErrors.Show<LoginResponseDto>(validationResult);

        // Find User
        User? user = await _userRepository.FindByIdentifierAsync(dto.Identifier);

        if (user == null)
            return OpreationResult<LoginResponseDto>.Failure(EnOpreationResults.NotFound, ["Invalid username/email or password."]);

        // Check Permissions
        if (!await _identityService.CheckPasswordAsync(user, dto.Password))
            return OpreationResult<LoginResponseDto>
                .Failure(EnOpreationResults.Failed, ["Invalid username/email or password."]);

        if (user.Status != UserStatus.Active)
            return OpreationResult<LoginResponseDto>
                .Failure(EnOpreationResults.Failed, ["Your account is locked", "please contact Admin"]);

        // Generate Refresh Token
        string refreshTokenRaw = _tokenService.GenerateRefreshToken();
        string refreshTokenHash = _tokenService.HashRefreshToken(refreshTokenRaw);
        DateTime refreshExpiresAt = DateTime.UtcNow.AddDays(_tokenSettings.RefreshTokenExpirationDays);
        RefreshToken refreshToken = TokenMapper.ToRefreshToken(refreshTokenHash, user.Id, refreshExpiresAt);

        // Add to DB And Save Changes
        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await _commitChanges.SaveChangesAsync(cancellationToken);

        // Generate Access Token
        string accessToken = _tokenService.GenerateAccessToken(UserMapper.ToAccessTokenUserDto(user));
        DateTime accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_tokenSettings.AccessTokenExpirationMinutes);
        var response = new LoginResponseDto(accessToken, accessTokenExpiresAt, refreshTokenRaw);

        return OpreationResult<LoginResponseDto>.Success(response);
    }
}
