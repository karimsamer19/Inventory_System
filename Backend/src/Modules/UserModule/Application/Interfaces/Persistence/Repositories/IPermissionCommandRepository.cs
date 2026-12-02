using UserModule.Application.Common.Results.Helpers;
using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IPermissionCommandRepository
{
    public Task<OpreationResult> CreateAsync(Permission permission, CancellationToken cancellationToken = default);
    public Task<OpreationResult> UpdateAsync(Permission permission, CancellationToken cancellationToken = default);
    public Task<OpreationResult> DeleteAsync(Permission permission, CancellationToken cancellationToken = default);
}
