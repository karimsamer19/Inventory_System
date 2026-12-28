using System;
using UserModule.Domain.Entities;

namespace UserModule.Application.Common.Mapping;

public class TokenMapper
{
    public static RefreshToken ToRefreshToken(string tokenHash, string userId, DateTime expiresAt)
    {
        return new(tokenHash, userId, expiresAt);
    }

    
}
