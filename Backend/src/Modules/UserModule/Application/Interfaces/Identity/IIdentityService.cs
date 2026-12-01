using UserModule.Application.Common.Results;
using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Identity;

public interface IIdentityService
{
    Task<IdentityOperationResult> CreateAsync(User user, string password, CancellationToken cancellationToken = default);
    Task<IdentityOperationResult> UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task<IdentityOperationResult> DeleteAsync(User user, CancellationToken cancellationToken = default);
}
