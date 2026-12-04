using System;
using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Security;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    string HashRefreshToken(string refreshToken);
}
