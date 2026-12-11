using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Authentication.Queries.GetCurrentUser;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Authentication.Queries;

[TestClass]
public class GetCurrentUserHandlerTests : AuthenticationHandlerTestBase
{
    private GetCurrentUserHandler CreateHandler()
        => new(CurrentUser, CreateUserRepository());

    [TestMethod]
    public async Task Handle_WhenCurrentUserExists_ReturnsMappedUserResponse()
    {
        var user = await SeedUserWithPasswordAsync(isActive: true);
        CurrentUser.UserId = user.Id;

        var result = await CreateHandler().Handle(
            new GetCurrentUserQuery(),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.IsNotNull(result.Data);
        Assert.AreEqual(user.Id, result.Data.Id);
        Assert.AreEqual(user.FirstName, result.Data.FirstName);
        Assert.AreEqual(user.LastName, result.Data.LastName);
        Assert.AreEqual(user.Email, result.Data.Email);
        Assert.AreEqual(user.UserName, result.Data.UserName);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public async Task Handle_WhenUserIdIsMissing_ReturnsFailure(string? userId)
    {
        CurrentUser.UserId = userId;

        var result = await CreateHandler().Handle(
            new GetCurrentUserQuery(),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCurrentUserDoesNotExistInDatabase_ReturnsNotFound()
    {
        CurrentUser.UserId = Guid.NewGuid().ToString();

        var result = await CreateHandler().Handle(
            new GetCurrentUserQuery(),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var user = await SeedUserWithPasswordAsync(isActive: true);
        CurrentUser.UserId = user.Id;

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new GetCurrentUserQuery(), cts.Token));
    }
}
