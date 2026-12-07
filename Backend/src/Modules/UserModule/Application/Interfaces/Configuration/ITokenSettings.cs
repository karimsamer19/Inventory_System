using System;

namespace UserModule.Application.Interfaces.Configuration;

public interface ITokenSettings
{
    int AccessTokenExpirationMinutes { get; }
    int RefreshTokenExpirationDays { get; }
}
