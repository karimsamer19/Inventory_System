using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.Authentication.Commands.Logout;
using UserModule.Application.Features.Authentication.Commands.Logout;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Authentication.Commands;

[TestClass]
public class LogoutHandlerTests : AuthenticationHandlerTestBase
{
    private LogoutHandler CreateHandler()
        => new(
            CreateTokenService(),
            CreateRefreshTokenRepository(),
            new LogoutCommandValidator(),
            CreateCommitChanges(),
            CurrentUser);

    [TestMethod]
    public async Task Handle_WhenTokenBelongsToCurrentUser_RevokesTokenAndPersists()
    {
        var user = await SeedUserWithPasswordAsync(isActive: true);
        var (tokenEntity, rawToken) = await SeedRefreshTokenAsync(user.Id);
        CurrentUser.UserId = user.Id;

        var result = await CreateHandler().Handle(
            new LogoutCommand(new LogoutDto(rawToken)),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.RefreshTokens.AsNoTracking()
            .SingleAsync(rt => rt.Id == tokenEntity.Id);
        Assert.IsTrue(saved.IsRevoked);
        Assert.IsNotNull(saved.RevokedAt);
    }

    [TestMethod]
    public async Task Handle_WhenValidationFails_ReturnsFailure()
    {
        var result = await CreateHandler().Handle(
            new LogoutCommand(new LogoutDto(string.Empty)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenTokenDoesNotExist_ReturnsSuccess()
    {
        var result = await CreateHandler().Handle(
            new LogoutCommand(new LogoutDto(CreateTokenService().GenerateRefreshToken())),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenTokenBelongsToAnotherUser_ReturnsFailureWithoutRevoking()
    {
        var owner = await SeedUserWithPasswordAsync(isActive: true);
        var otherUser = await SeedUserWithPasswordAsync(isActive: true);
        var (tokenEntity, rawToken) = await SeedRefreshTokenAsync(owner.Id);
        CurrentUser.UserId = otherUser.Id;

        var result = await CreateHandler().Handle(
            new LogoutCommand(new LogoutDto(rawToken)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.RefreshTokens.AsNoTracking()
            .SingleAsync(rt => rt.Id == tokenEntity.Id);
        Assert.IsFalse(saved.IsRevoked);
    }

    [TestMethod]
    public async Task Handle_WhenTokenIsAlreadyRevoked_ReturnsSuccess()
    {
        var user = await SeedUserWithPasswordAsync(isActive: true);
        var (_, rawToken) = await SeedRefreshTokenAsync(user.Id, revoked: true);
        CurrentUser.UserId = user.Id;

        var result = await CreateHandler().Handle(
            new LogoutCommand(new LogoutDto(rawToken)),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var user = await SeedUserWithPasswordAsync(isActive: true);
        var (_, rawToken) = await SeedRefreshTokenAsync(user.Id);
        CurrentUser.UserId = user.Id;

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                new LogoutCommand(new LogoutDto(rawToken)),
                cts.Token));
    }
}
