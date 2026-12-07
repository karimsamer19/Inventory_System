using UserModule.Application.DTOs.Authentication.Tokens;

namespace UserModule.Application.Interfaces.Security;

public interface ITokenService
{
    string GenerateAccessToken(AccessTokenUserDto userData);
    string GenerateRefreshToken();
    string HashRefreshToken(string refreshToken);
}
