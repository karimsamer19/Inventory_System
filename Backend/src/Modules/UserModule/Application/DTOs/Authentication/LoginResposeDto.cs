namespace UserModule.Application.DTOs.Authentication;

public record LoginResponseDto(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken
);