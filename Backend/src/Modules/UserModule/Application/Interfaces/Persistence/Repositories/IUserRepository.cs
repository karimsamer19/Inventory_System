using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IUserRepository
{
    public Task<User?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    public Task<User?> FindByNameAsync(string username, CancellationToken cancellationToken = default);
    public Task<User?> FindByIdentifierAsync(string identifier,CancellationToken cancellationToken = default);
}