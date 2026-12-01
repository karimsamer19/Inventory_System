using UserModule.Application.Common.Results.Enums;
using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IPermissionCommandRepository
{
    public Task<EnRepositoryResults> CreateAsync(Permission permission, CancellationToken cancellationToken = default);
    public Task<EnRepositoryResults> UpdateAsync(Guid permissionId, Permission permission, CancellationToken cancellationToken = default);
    public Task<EnRepositoryResults> DeleteAsync(Guid permissionId, CancellationToken cancellationToken = default);
}
