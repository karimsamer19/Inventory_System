using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class RefreshTokenRepository(UserDbContext userDbContext) : IRefreshTokenRepository
{
    public async Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await userDbContext.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken: cancellationToken);
    }
    public async Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        await userDbContext.RefreshTokens.AddAsync(refreshToken, cancellationToken);
    }
    public async Task UpdateAsync(RefreshToken token, CancellationToken cancellationToken = default)
    {
        userDbContext.RefreshTokens.Update(token);
    }


}