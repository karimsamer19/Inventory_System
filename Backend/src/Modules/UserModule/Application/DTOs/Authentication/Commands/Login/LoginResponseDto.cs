namespace UserModule.Application.DTOs.Authentication.Commands.Login;

public record LoginResponseDto(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken
);