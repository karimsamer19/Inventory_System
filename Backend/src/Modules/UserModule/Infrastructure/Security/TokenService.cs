using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UserModule.Application.DTOs.Authentication.Tokens;
using UserModule.Application.Interfaces.Security;
using UserModule.Infrastructure.Configuration;
using System.Security.Cryptography;

namespace UserModule.Infrastructure.Security;

public class TokenService(IOptions<JwtOptions> jwtOptions) : ITokenService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public string GenerateAccessToken(AccessTokenUserDto userData)
    {
        ArgumentNullException.ThrowIfNull(userData);


        var securityKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        // Cliams
        ICollection<Claim> claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userData.UserId),
            new(JwtRegisteredClaimNames.Email, userData.Email),
            new(JwtRegisteredClaimNames.GivenName, userData.FirstName),
            new(JwtRegisteredClaimNames.FamilyName, userData.LastName),
            new(ClaimTypes.Role, userData.Role),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        // Add Permission Claims
        foreach (var permission in userData.Permissions)
        {
            claims.Add(new Claim("permission", permission));
        }

        // Token
        JwtSecurityToken token = new(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpirationMinutes),
            signingCredentials: credentials
        );

        //  Serialize JWT
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        // 1. Generate 32 random bytes
        var randomBytes = RandomNumberGenerator.GetBytes(32);

        // 2. Convert bytes to Base64
        var refreshToken = Convert.ToBase64String(randomBytes);

        // 3. Make the result URL-safe
        return refreshToken
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    public string HashRefreshToken(string refreshToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);

        var tokenBytes = Encoding.UTF8.GetBytes(refreshToken);
        var hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToBase64String(hashBytes);
    }
}
