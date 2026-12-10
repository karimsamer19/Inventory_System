using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IPermissionRepository
{
    Task<Permission?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Permission?> GetByTitleAsync(string title, CancellationToken cancellationToken = default);
    Task<ICollection<Permission>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsByTitleAsync(string title);
}
