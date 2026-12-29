using Ardalis.Result;
using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Identity;

public interface IIdentityService
{
    Task<Result> CreateAsync(User user, string password, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> CheckPasswordAsync(User user, string password);
}
