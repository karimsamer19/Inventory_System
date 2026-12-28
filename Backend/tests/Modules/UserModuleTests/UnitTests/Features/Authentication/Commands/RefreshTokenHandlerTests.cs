using Ardalis.Result;
using UserModule.Application.DTOs.Authentication.Commands.TokenRefresh;
using UserModule.Application.Features.Authentication.Commands.TokenRefresh;

namespace UserModuleTests.UnitTests.Features.Authentication.Commands;

[TestClass]
public class RefreshTokenHandlerTests
{
    private static RefreshTokenHandler CreateHandler(
        FakeAuthenticationUserRepository userRepository,
        FakeAuthenticationTokenService tokenService,
        FakeAuthenticationRefreshTokenRepository refreshTokenRepository,
        FakeAuthenticationCommitChanges commitChanges)
        => new(
            userRepository,
            tokenService,
            refreshTokenRepository,
            new RefreshTokenValidator(),
            new FakeAuthenticationTokenSettings(),
            commitChanges,
            new FakeAuthenticationCurrentUserService());

    [TestMethod]
    public async Task Handle_WhenValidationFails_ReturnsFailureWithoutLookingUpToken()
    {
        var refreshRepository = new FakeAuthenticationRefreshTokenRepository();
        var commitChanges = new FakeAuthenticationCommitChanges();
        var handler = CreateHandler(
            new FakeAuthenticationUserRepository(),
            new FakeAuthenticationTokenService(),
            refreshRepository,
            commitChanges);

        var result = await handler.Handle(
            new RefreshTokenCommand(null!),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.Invalid, result.Status);
        Assert.IsNotEmpty(result.ValidationErrors);
        Assert.AreEqual(0, refreshRepository.FindCallCount);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenTokenIsNotFound_ReturnsNotFound()
    {
        var refreshRepository = new FakeAuthenticationRefreshTokenRepository();
        var handler = CreateHandler(
            new FakeAuthenticationUserRepository(),
            new FakeAuthenticationTokenService(),
            refreshRepository,
            new FakeAuthenticationCommitChanges());

        var result = await handler.Handle(
            new RefreshTokenCommand(new RefreshTokenDto("current-refresh-token")),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.AreEqual("hash:current-refresh-token", refreshRepository.RequestedHash);
    }

    [TestMethod]
    public async Task Handle_WhenTokenIsRevoked_ReturnsFailure()
    {
        var token = AuthenticationTestData.CreateRefreshToken(AuthenticationTestData.UserId);
        token.Revoke();
        var handler = CreateHandler(
            new FakeAuthenticationUserRepository(),
            new FakeAuthenticationTokenService(),
            new FakeAuthenticationRefreshTokenRepository { Token = token },
            new FakeAuthenticationCommitChanges());

        var result = await handler.Handle(
            new RefreshTokenCommand(new RefreshTokenDto("current-refresh-token")),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.Error, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenTokenIsExpired_ReturnsFailure()
    {
        var token = AuthenticationTestData.CreateExpiredRefreshToken(AuthenticationTestData.UserId);
        var handler = CreateHandler(
            new FakeAuthenticationUserRepository(),
            new FakeAuthenticationTokenService(),
            new FakeAuthenticationRefreshTokenRepository { Token = token },
            new FakeAuthenticationCommitChanges());

        var result = await handler.Handle(
            new RefreshTokenCommand(new RefreshTokenDto("current-refresh-token")),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.Error, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenUserIsNotFound_ReturnsNotFound()
    {
        var token = AuthenticationTestData.CreateRefreshToken(AuthenticationTestData.UserId);
        var userRepository = new FakeAuthenticationUserRepository();
        var handler = CreateHandler(
            userRepository,
            new FakeAuthenticationTokenService(),
            new FakeAuthenticationRefreshTokenRepository { Token = token },
            new FakeAuthenticationCommitChanges());

        var result = await handler.Handle(
            new RefreshTokenCommand(new RefreshTokenDto("current-refresh-token")),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.AreEqual(AuthenticationTestData.UserId, userRepository.RequestedId);
    }

    [TestMethod]
    public async Task Handle_WhenUserIsNotActive_ReturnsFailure()
    {
        var user = AuthenticationTestData.CreateUser();
        var token = AuthenticationTestData.CreateRefreshToken(user.Id);
        var userRepository = new FakeAuthenticationUserRepository { UserById = user };
        var handler = CreateHandler(
            userRepository,
            new FakeAuthenticationTokenService(),
            new FakeAuthenticationRefreshTokenRepository { Token = token },
            new FakeAuthenticationCommitChanges());

        var result = await handler.Handle(
            new RefreshTokenCommand(new RefreshTokenDto("current-refresh-token")),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.Error, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenTokenAndUserAreValid_ReplacesTokenAndReturnsNewCredentials()
    {
        var user = AuthenticationTestData.CreateUser(active: true);
        var token = AuthenticationTestData.CreateRefreshToken(user.Id);
        var userRepository = new FakeAuthenticationUserRepository { UserById = user };
        var tokenService = new FakeAuthenticationTokenService();
        var refreshRepository = new FakeAuthenticationRefreshTokenRepository { Token = token };
        using var cts = new CancellationTokenSource();
        var commitChanges = new FakeAuthenticationCommitChanges();
        var handler = CreateHandler(userRepository, tokenService, refreshRepository, commitChanges);

        var result = await handler.Handle(
            new RefreshTokenCommand(new RefreshTokenDto("current-refresh-token")),
            cts.Token);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(FakeAuthenticationTokenService.AccessToken, result.Value.AccessToken);
        Assert.AreEqual(FakeAuthenticationTokenService.RefreshToken, result.Value.RefreshToken);
        Assert.IsTrue(token.IsRevoked);
        Assert.IsNotNull(refreshRepository.AddedToken);
        Assert.AreEqual(user.Id, refreshRepository.AddedToken.UserId);
        Assert.AreEqual(cts.Token, userRepository.LastCancellationToken);
        Assert.AreEqual(cts.Token, refreshRepository.LastCancellationToken);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }
}
