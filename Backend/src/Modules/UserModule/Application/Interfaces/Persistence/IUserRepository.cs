using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces;

public interface IUserRepository
{
    public Task<User?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    // public Task AddAsync(User user, CancellationToken cancellationToken = default);
    // public Task UpdateAsync(User user, CancellationToken cancellationToken = default);
    // public Task DeleteAsync(User user, CancellationToken cancellationToken = default);
}