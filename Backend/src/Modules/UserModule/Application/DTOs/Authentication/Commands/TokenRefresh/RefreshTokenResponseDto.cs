using System;

namespace UserModule.Application.DTOs.Authentication.Commands.TokenRefresh;

public record RefreshTokenResponseDto(
    string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt, DateTime RefreshTokenExpiresAt);