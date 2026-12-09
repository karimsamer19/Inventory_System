using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IRoleRepository
{
    Task<Role?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Role?> GetByTitleAsync(string title);
    Task<ICollection<Role>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsByTitleAsync(string title);
    Task<Role?> FindDefaultRole(CancellationToken cancellationToken = default);
}
