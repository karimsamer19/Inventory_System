using UserModule.Application.Common.Results.Helpers;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IRoleCommandRepository
{
    public Task<OpreationResult> CreateAsync(Role role, CancellationToken cancellationToken = default);
    public Task<OpreationResult> UpdateAsync(Role role, CancellationToken cancellationToken = default);
    public Task<OpreationResult> UpdateStatusAsync(Guid roleId, RoleStatus status, CancellationToken cancellationToken = default);
    public Task<OpreationResult> DeleteAsync(Role role, CancellationToken cancellationToken = default);
    public Task<OpreationResult> AddPermissionAsync(
        Guid roleId, Guid permissionId, CancellationToken cancellationToken = default);

    public Task<OpreationResult> RemovePermissionAsync(
        Guid roleId, Guid permissionId, CancellationToken cancellationToken = default);

}
