using Ardalis.Result;
using UserModule.Application.DTOs.Authentication.Commands.Logout;
using UserModule.Application.Features.Authentication.Commands.Logout;

namespace UserModuleTests.UnitTests.Features.Authentication.Commands;

[TestClass]
public class LogoutHandlerTests
{
    private static LogoutHandler CreateHandler(
        FakeAuthenticationTokenService tokenService,
        FakeAuthenticationRefreshTokenRepository refreshTokenRepository,
        FakeAuthenticationCommitChanges commitChanges,
        FakeAuthenticationCurrentUserService currentUser)
        => new(
            tokenService,
            refreshTokenRepository,
            new LogoutCommandValidator(),
            commitChanges,
            currentUser);

    [TestMethod]
    public async Task Handle_WhenValidationFails_ReturnsFailure()
    {
        var handler = CreateHandler(
            new FakeAuthenticationTokenService(),
            new FakeAuthenticationRefreshTokenRepository(),
            new FakeAuthenticationCommitChanges(),
            new FakeAuthenticationCurrentUserService());

        var result = await handler.Handle(new LogoutCommand(new LogoutDto("")), CancellationToken.None);

        Assert.AreEqual(ResultStatus.Invalid, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenTokenIsNotFound_ReturnsSuccessWithoutSaving()
    {
        var repository = new FakeAuthenticationRefreshTokenRepository();
        var commitChanges = new FakeAuthenticationCommitChanges();
        var handler = CreateHandler(
            new FakeAuthenticationTokenService(),
            repository,
            commitChanges,
            new FakeAuthenticationCurrentUserService());

        var result = await handler.Handle(new LogoutCommand(new LogoutDto("current-refresh-token")), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual("hash:current-refresh-token", repository.RequestedHash);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenTokenBelongsToAnotherUser_ReturnsFailureWithoutRevoking()
    {
        var token = AuthenticationTestData.CreateRefreshToken("another-user");
        var repository = new FakeAuthenticationRefreshTokenRepository { Token = token };
        var commitChanges = new FakeAuthenticationCommitChanges();
        var handler = CreateHandler(
            new FakeAuthenticationTokenService(),
            repository,
            commitChanges,
            new FakeAuthenticationCurrentUserService { UserId = AuthenticationTestData.UserId });

        var result = await handler.Handle(new LogoutCommand(new LogoutDto("current-refresh-token")), CancellationToken.None);

        Assert.AreEqual(ResultStatus.Forbidden, result.Status);
        Assert.IsFalse(token.IsRevoked);
        Assert.IsNull(repository.UpdatedToken);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenTokenIsAlreadyRevoked_ReturnsSuccessWithoutSaving()
    {
        var token = AuthenticationTestData.CreateRefreshToken(AuthenticationTestData.UserId);
        token.Revoke();
        var repository = new FakeAuthenticationRefreshTokenRepository { Token = token };
        var commitChanges = new FakeAuthenticationCommitChanges();
        var handler = CreateHandler(
            new FakeAuthenticationTokenService(),
            repository,
            commitChanges,
            new FakeAuthenticationCurrentUserService { UserId = AuthenticationTestData.UserId });

        var result = await handler.Handle(new LogoutCommand(new LogoutDto("current-refresh-token")), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNull(repository.UpdatedToken);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenTokenBelongsToCurrentUser_RevokesAndSavesIt()
    {
        var token = AuthenticationTestData.CreateRefreshToken(AuthenticationTestData.UserId);
        var repository = new FakeAuthenticationRefreshTokenRepository { Token = token };
        using var cts = new CancellationTokenSource();
        var commitChanges = new FakeAuthenticationCommitChanges();
        var handler = CreateHandler(
            new FakeAuthenticationTokenService(),
            repository,
            commitChanges,
            new FakeAuthenticationCurrentUserService { UserId = AuthenticationTestData.UserId });

        var result = await handler.Handle(
            new LogoutCommand(new LogoutDto("current-refresh-token")),
            cts.Token);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsTrue(token.IsRevoked);
        Assert.AreSame(token, repository.UpdatedToken);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, repository.LastCancellationToken);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }
}
