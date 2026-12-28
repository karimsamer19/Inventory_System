using Ardalis.Result;
using FluentValidation;
using Mediator;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;
using UserModule.Application.Interfaces.Security;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Authentication.Commands.Logout;

public class LogoutHandler(
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository,
    IValidator<LogoutCommand> validator,
    ICommitChanges commitChanges,
    ICurrentUserService currentUser) : IRequestHandler<LogoutCommand, Result>
{
    public async ValueTask<Result> Handle(
        LogoutCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            return Result.Invalid(
                validationResult.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage)).ToList());

        string hash = tokenService.HashRefreshToken(command.Dto.RefreshToken);
        RefreshToken? refreshToken = await refreshTokenRepository.FindByHashAsync(hash, cancellationToken);

        if (refreshToken is null)
            return Result.Success();

        if (refreshToken.UserId != currentUser.UserId)
            return Result.Forbidden("You do not have permission to revoke this token.");

        if (refreshToken.IsRevoked)
            return Result.Success();

        refreshToken.Revoke();
        await refreshTokenRepository.UpdateAsync(refreshToken, cancellationToken);

        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
