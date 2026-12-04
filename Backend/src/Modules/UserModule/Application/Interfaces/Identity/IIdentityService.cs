using UserModule.Application.Common.Results.Helpers;
using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Identity;

public interface IIdentityService
{
    Task<OpreationResult> CreateAsync(User user, string password, CancellationToken cancellationToken = default);
    Task<OpreationResult> UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task<OpreationResult> DeleteAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> CheckPasswordAsync(User user, string password, CancellationToken cancellationToken = default);
}
