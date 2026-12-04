using UserModule.Application.DTOs.Authentication;

namespace UserModule.Application.Interfaces.Security;

public interface ITokenService
{
    string GenerateAccessToken(AccessTokenUserDto userData);
    string GenerateRefreshToken();
    string HashRefreshToken(string refreshToken);
}
