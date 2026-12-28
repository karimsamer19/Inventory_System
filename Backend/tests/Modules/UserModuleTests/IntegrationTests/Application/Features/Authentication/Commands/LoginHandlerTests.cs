using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using UserModuleTests.Data;
using Ardalis.Result;
using UserModule.Application.DTOs.Authentication.Commands.Login;
using UserModule.Application.Features.Authentication.Commands.Login;

namespace UserModuleTests.IntegrationTests.Application.Features.Authentication.Commands;

[TestClass]
public class LoginHandlerTests : AuthenticationHandlerTestBase
{
    private LoginHandler CreateHandler()
        => new(
            CreateIdentityService(),
            CreateUserRepository(),
            CreateTokenService(),
            CreateRefreshTokenRepository(),
            new LoginValidator(),
            CreateTokenSettings(),
            CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenEmailAndPasswordAreValidForActiveUser_ReturnsTokensAndPersistsRefreshToken()
    {
        var role = await SeedRoleAsync(isActive: true, permissions: "user.view");
        var email = UserTestData.UniqueEmail();
        var user = await SeedUserWithPasswordAsync(isActive: true, email: email, roleId: role.Id);

        var result = await CreateHandler().Handle(
            new LoginCommand(new LoginUserDto(email, ValidPassword)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);
        Assert.IsNotNull(result.Value);
        Assert.IsFalse(string.IsNullOrWhiteSpace(result.Value.AccessToken));
        Assert.IsFalse(string.IsNullOrWhiteSpace(result.Value.RefreshToken));

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.Value.AccessToken);
        Assert.AreEqual(user.Id, jwt.Subject);
        Assert.AreEqual(role.Title, jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
        Assert.IsFalse(jwt.Claims.Any(c => c.Type == "permission"));

        Context.ChangeTracker.Clear();

        var expectedHash = CreateTokenService().HashRefreshToken(result.Value.RefreshToken);
        var savedToken = await Context.RefreshTokens.AsNoTracking()
            .SingleOrDefaultAsync(rt => rt.TokenHash == expectedHash);

        Assert.IsNotNull(savedToken);
        Assert.AreEqual(user.Id, savedToken.UserId);
        Assert.IsFalse(savedToken.IsRevoked);
    }

    [TestMethod]
    public async Task Handle_WhenUserNameAndPasswordAreValid_ReturnsSuccess()
    {
        var userName = UserTestData.UniqueUserName();
        await SeedUserWithPasswordAsync(isActive: true, userName: userName);

        var result = await CreateHandler().Handle(
            new LoginCommand(new LoginUserDto(userName, ValidPassword)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Value);
    }

    [TestMethod]
    public async Task Handle_WhenValidationFails_ReturnsFailureWithoutCreatingRefreshToken()
    {
        var result = await CreateHandler().Handle(
            new LoginCommand(new LoginUserDto(string.Empty, string.Empty)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Invalid, result.Status);
        Assert.IsNotEmpty(result.ValidationErrors);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            new LoginCommand(new LoginUserDto(UserTestData.UniqueEmail(), ValidPassword)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenPasswordIsWrong_ReturnsFailureWithoutPersistingRefreshToken()
    {
        var email = UserTestData.UniqueEmail();
        var user = await SeedUserWithPasswordAsync(isActive: true, email: email);

        var result = await CreateHandler().Handle(
            new LoginCommand(new LoginUserDto(email, "WrongP@ssw0rd!")),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Error, result.Status);

        var tokenCount = await Context.RefreshTokens.CountAsync(rt => rt.UserId == user.Id);
        Assert.AreEqual(0, tokenCount);
    }

    [TestMethod]
    public async Task Handle_WhenUserIsNotActive_ReturnsFailureWithoutPersistingRefreshToken()
    {
        var email = UserTestData.UniqueEmail();
        var user = await SeedUserWithPasswordAsync(isActive: false, email: email);

        var result = await CreateHandler().Handle(
            new LoginCommand(new LoginUserDto(email, ValidPassword)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Error, result.Status);

        var tokenCount = await Context.RefreshTokens.CountAsync(rt => rt.UserId == user.Id);
        Assert.AreEqual(0, tokenCount);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var email = UserTestData.UniqueEmail();
        await SeedUserWithPasswordAsync(isActive: true, email: email);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(
                new LoginCommand(new LoginUserDto(email, ValidPassword)),
                cts.Token));
    }
}
