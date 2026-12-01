using UserModule.Application.Common.Results.Enums;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IRoleCommandRepository
{
    public Task<EnRepositoryResults> CreateAsync(Role role, CancellationToken cancellationToken = default);
    public Task<EnRepositoryResults> UpdateAsync(Guid roleId, Role role, CancellationToken cancellationToken = default);
    public Task<EnRepositoryResults> UpdateStatusAsync(Guid roleId, RoleStatus status, CancellationToken cancellationToken = default);
    public Task<EnRepositoryResults> DeleteAsync(Guid roleId, CancellationToken cancellationToken = default);
    public Task<EnRepositoryResults> AddPermissionAsync(
        Guid roleId, Guid permissionId, CancellationToken cancellationToken = default);

    public Task<EnRepositoryResults> RemovePermissionAsync(
        Guid roleId, Guid permissionId, CancellationToken cancellationToken = default);

}
