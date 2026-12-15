using FluentValidation;
using UserModule.Application.Common.Errors;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Security;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Authentication.Commands.Logout;

public class LogoutHandler(ITokenService tokenService, IRefreshTokenRepository refreshTokenRepository,
    IValidator<LogoutCommand> validator, ICommitChanges commitChanges, ICurrentUserService currentUser)
{
    public async Task<OpreationResult> Handle(
        LogoutCommand command, CancellationToken cancellationToken = default)
    {

        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            return ShowErrors.Show(validationResult);

        string hash = tokenService.HashRefreshToken(command.Dto.RefreshToken);
        RefreshToken? refreshToken = await refreshTokenRepository.FindByHashAsync(hash, cancellationToken);

        if (refreshToken is null)
            return OpreationResult.Success();

        if (refreshToken.UserId != currentUser.UserId)
            return OpreationResult.Failure(
                EnOpreationResults.Failed, ["You do not have permission to revoke this token."]);

        if (refreshToken.IsRevoked)
            return OpreationResult.Success();

        refreshToken.Revoke();
        await refreshTokenRepository.UpdateAsync(refreshToken, cancellationToken);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return OpreationResult.Success();
    }
}