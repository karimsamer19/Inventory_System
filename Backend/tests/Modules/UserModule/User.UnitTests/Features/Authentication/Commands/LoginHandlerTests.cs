using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.Authentication.Commands.Login;
using UserModule.Application.Features.Authentication.Commands.Login;

namespace Tests.Modules.UserModule.UnitTests.Features.Authentication.Commands;

[TestClass]
public class LoginHandlerTests
{
    private static LoginHandler CreateHandler(
        FakeAuthenticationIdentityService identityService,
        FakeAuthenticationUserRepository userRepository,
        FakeAuthenticationTokenService tokenService,
        FakeAuthenticationRefreshTokenRepository refreshTokenRepository,
        FakeAuthenticationCommitChanges commitChanges)
        => new(
            identityService,
            userRepository,
            tokenService,
            refreshTokenRepository,
            new LoginValidator(),
            new FakeAuthenticationTokenSettings(),
            commitChanges);

    [TestMethod]
    public async Task Handle_WhenValidationFails_ReturnsFailureWithoutLookingUpUser()
    {
        var identityService = new FakeAuthenticationIdentityService();
        var userRepository = new FakeAuthenticationUserRepository();
        var handler = CreateHandler(
            identityService,
            userRepository,
            new FakeAuthenticationTokenService(),
            new FakeAuthenticationRefreshTokenRepository(),
            new FakeAuthenticationCommitChanges());

        var result = await handler.Handle(new LoginCommand(new LoginUserDto("", "")));

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.AreEqual(0, userRepository.FindByIdentifierCallCount);
    }

    [TestMethod]
    public async Task Handle_WhenUserIsNotFound_ReturnsNotFound()
    {
        var userRepository = new FakeAuthenticationUserRepository();
        var handler = CreateHandler(
            new FakeAuthenticationIdentityService(),
            userRepository,
            new FakeAuthenticationTokenService(),
            new FakeAuthenticationRefreshTokenRepository(),
            new FakeAuthenticationCommitChanges());

        var result = await handler.Handle(
            new LoginCommand(new LoginUserDto("test_user", "Password123")));

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual("test_user", userRepository.RequestedIdentifier);
    }

    [TestMethod]
    public async Task Handle_WhenPasswordIsIncorrect_ReturnsFailureWithoutSaving()
    {
        var user = AuthenticationTestData.CreateUser(active: true);
        var userRepository = new FakeAuthenticationUserRepository { UserByIdentifier = user };
        var identityService = new FakeAuthenticationIdentityService();
        var commitChanges = new FakeAuthenticationCommitChanges();
        var handler = CreateHandler(
            identityService,
            userRepository,
            new FakeAuthenticationTokenService(),
            new FakeAuthenticationRefreshTokenRepository(),
            commitChanges);

        var result = await handler.Handle(
            new LoginCommand(new LoginUserDto("test_user", "WrongPassword")));

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.AreSame(user, identityService.CheckedUser);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenUserIsNotActive_ReturnsFailureWithoutSaving()
    {
        var user = AuthenticationTestData.CreateUser();
        var userRepository = new FakeAuthenticationUserRepository { UserByIdentifier = user };
        var identityService = new FakeAuthenticationIdentityService { PasswordIsValid = true };
        var commitChanges = new FakeAuthenticationCommitChanges();
        var handler = CreateHandler(
            identityService,
            userRepository,
            new FakeAuthenticationTokenService(),
            new FakeAuthenticationRefreshTokenRepository(),
            commitChanges);

        var result = await handler.Handle(
            new LoginCommand(new LoginUserDto("test_user", "Password123")));

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenCredentialsAreValid_IssuesTokensAndSavesRefreshToken()
    {
        var user = AuthenticationTestData.CreateUser(active: true);
        var userRepository = new FakeAuthenticationUserRepository { UserByIdentifier = user };
        var identityService = new FakeAuthenticationIdentityService { PasswordIsValid = true };
        var tokenService = new FakeAuthenticationTokenService();
        var refreshTokenRepository = new FakeAuthenticationRefreshTokenRepository();
        var commitChanges = new FakeAuthenticationCommitChanges();
        using var cts = new CancellationTokenSource();
        var handler = CreateHandler(
            identityService,
            userRepository,
            tokenService,
            refreshTokenRepository,
            commitChanges);

        var result = await handler.Handle(
            new LoginCommand(new LoginUserDto("test_user", "Password123")),
            cts.Token);

        Assert.IsTrue(result.Succeeded);
        Assert.IsNotNull(result.Data);
        Assert.AreEqual(FakeAuthenticationTokenService.AccessToken, result.Data.AccessToken);
        Assert.AreEqual(FakeAuthenticationTokenService.RefreshToken, result.Data.RefreshToken);
        Assert.IsNotNull(tokenService.AccessTokenUser);
        Assert.AreEqual(user.Id, tokenService.AccessTokenUser.UserId);
        Assert.IsNotNull(refreshTokenRepository.AddedToken);
        Assert.AreEqual(user.Id, refreshTokenRepository.AddedToken.UserId);
        Assert.AreEqual($"hash:{FakeAuthenticationTokenService.RefreshToken}", refreshTokenRepository.AddedToken.TokenHash);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, refreshTokenRepository.LastCancellationToken);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }
}
