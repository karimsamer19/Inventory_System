using Microsoft.AspNetCore.Identity;
using UserModule.Application.Common.Results;
using UserModule.Application.Interfaces.Identity;
using UserModule.Domain.Entities;

namespace UserModule.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<User> _userManager;

    public IdentityService(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IdentityOperationResult> CreateAsync(
        User user, string password, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _userManager.CreateAsync(user, password);

        return MapResult(result);
    }

    public async Task<IdentityOperationResult> DeleteAsync(
        User user,CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _userManager.DeleteAsync(user);

        return MapResult(result);
    }

    public async Task<IdentityOperationResult> UpdateAsync(
        User user,CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _userManager.UpdateAsync(user);

        return MapResult(result);
    }

    private static IdentityOperationResult MapResult(IdentityResult result)
    {
        if (result.Succeeded)
            return IdentityOperationResult.Success();

        var errors = result.Errors
            .Select(error => error.Description);

        return IdentityOperationResult.Failure(errors);
    }
}
