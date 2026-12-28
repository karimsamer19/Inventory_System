using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Ardalis.Result;
using UserModule.Application.DTOs.Authentication.Commands.TokenRefresh;
using UserModule.Application.Features.Authentication.Commands.TokenRefresh;

namespace UserModuleTests.IntegrationTests.Application.Features.Authentication.Commands;

[TestClass]
public class RefreshTokenHandlerTests : AuthenticationHandlerTestBase
{
    private RefreshTokenHandler CreateHandler()
        => new(
            CreateUserRepository(),
            CreateTokenService(),
            CreateRefreshTokenRepository(),
            new RefreshTokenValidator(),
            CreateTokenSettings(),
            CreateCommitChanges(),
            CurrentUser);

    [TestMethod]
    public async Task Handle_WhenRefreshTokenIsValid_RotatesTokenAndReturnsNewTokens()
    {
        var role = await SeedRoleAsync(isActive: true, permissions: "user.view");
        var user = await SeedUserWithPasswordAsync(isActive: true, roleId: role.Id);
        var (oldToken, rawOldToken) = await SeedRefreshTokenAsync(user.Id);

        var result = await CreateHandler().Handle(
            new RefreshTokenCommand(new RefreshTokenDto(rawOldToken)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);
        Assert.IsNotNull(result.Value);
        Assert.IsFalse(string.IsNullOrWhiteSpace(result.Value.AccessToken));
        Assert.IsFalse(string.IsNullOrWhiteSpace(result.Value.RefreshToken));
        Assert.AreNotEqual(rawOldToken, result.Value.RefreshToken);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.Value.AccessToken);
        Assert.AreEqual(user.Id, jwt.Subject);
        Assert.AreEqual(role.Title, jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
        Assert.IsFalse(jwt.Claims.Any(c => c.Type == "permission"));

        Context.ChangeTracker.Clear();

        var newHash = CreateTokenService().HashRefreshToken(result.Value.RefreshToken);
        var updatedOldToken = await Context.RefreshTokens.AsNoTracking()
            .SingleAsync(rt => rt.Id == oldToken.Id);
        var createdNewToken = await Context.RefreshTokens.AsNoTracking()
            .SingleOrDefaultAsync(rt => rt.TokenHash == newHash);

        Assert.IsTrue(updatedOldToken.IsRevoked);
        Assert.IsNotNull(createdNewToken);
        Assert.AreEqual(createdNewToken.Id, updatedOldToken.ReplacedByTokenId);
        Assert.AreEqual(user.Id, createdNewToken.UserId);
        Assert.IsFalse(createdNewToken.IsRevoked);
    }

    [TestMethod]
    public async Task Handle_WhenValidationFails_ReturnsFailure()
    {
        var result = await CreateHandler().Handle(
            new RefreshTokenCommand(null!),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Invalid, result.Status);
        Assert.IsNotEmpty(result.ValidationErrors);
    }

    [TestMethod]
    public async Task Handle_WhenRefreshTokenDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            new RefreshTokenCommand(new RefreshTokenDto(CreateTokenService().GenerateRefreshToken())),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenRefreshTokenIsRevoked_ReturnsFailure()
    {
        var user = await SeedUserWithPasswordAsync(isActive: true);
        var (_, rawToken) = await SeedRefreshTokenAsync(user.Id, revoked: true);

        var result = await CreateHandler().Handle(
            new RefreshTokenCommand(new RefreshTokenDto(rawToken)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Error, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenRefreshTokenIsExpired_ReturnsFailure()
    {
        var user = await SeedUserWithPasswordAsync(isActive: true);
        var (_, rawToken) = await SeedRefreshTokenAsync(
            user.Id,
            expiresAt: DateTime.UtcNow.AddMilliseconds(50));
        await Task.Delay(80);

        var result = await CreateHandler().Handle(
            new RefreshTokenCommand(new RefreshTokenDto(rawToken)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Error, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenUserIsNotActive_ReturnsFailureWithoutRotatingToken()
    {
        var user = await SeedUserWithPasswordAsync(isActive: false);
        var (oldToken, rawToken) = await SeedRefreshTokenAsync(user.Id);

        var result = await CreateHandler().Handle(
            new RefreshTokenCommand(new RefreshTokenDto(rawToken)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Error, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.RefreshTokens.AsNoTracking()
            .SingleAsync(rt => rt.Id == oldToken.Id);
        Assert.IsFalse(saved.IsRevoked);
        Assert.AreEqual(1, await Context.RefreshTokens.CountAsync(rt => rt.UserId == user.Id));
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var user = await SeedUserWithPasswordAsync(isActive: true);
        var (_, rawToken) = await SeedRefreshTokenAsync(user.Id);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(
                new RefreshTokenCommand(new RefreshTokenDto(rawToken)),
                cts.Token));
    }
}
