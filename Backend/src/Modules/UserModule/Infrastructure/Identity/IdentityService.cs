using Microsoft.AspNetCore.Identity;
using UserModule.Application.Common.Results;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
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

    public async Task<OpreationResult> CreateAsync(
        User user, string password, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _userManager.CreateAsync(user, password);

        return ReturnResult(result);
    }

    public async Task<OpreationResult> DeleteAsync(
        User user, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _userManager.DeleteAsync(user);

        return ReturnResult(result);
    }

    public async Task<OpreationResult> UpdateAsync(
        User user, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _userManager.UpdateAsync(user);

        return ReturnResult(result);
    }
    public async Task<bool> CheckPasswordAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await _userManager.CheckPasswordAsync(user, password);
    }

    //? ---------- Private Methods ---------- ?//
    private static OpreationResult ReturnResult(IdentityResult result)
    {
        if (result.Succeeded)
            return OpreationResult.Success();

        var errors = result.Errors
            .Select(error => $"{error.Code}: {error.Description}");

        return OpreationResult.Failure(
            EnOpreationResults.Failed,
            errors);
    }


}
