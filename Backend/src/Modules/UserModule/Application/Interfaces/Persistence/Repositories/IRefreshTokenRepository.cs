using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task AddAsync(RefreshToken refreshToken,CancellationToken cancellationToken = default);
}
