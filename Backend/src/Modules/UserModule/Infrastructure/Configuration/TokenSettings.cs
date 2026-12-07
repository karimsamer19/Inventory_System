using Microsoft.Extensions.Options;
using UserModule.Application.Interfaces.Configuration;

namespace UserModule.Infrastructure.Configuration;

public class TokenSettings(IOptions<JwtOptions> jwtOptions) : ITokenSettings
{
    public int RefreshTokenExpirationDays => jwtOptions.Value.RefreshTokenExpirationDays;
    public int AccessTokenExpirationMinutes => jwtOptions.Value.AccessTokenExpirationMinutes;
}