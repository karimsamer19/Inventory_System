using Ardalis.Result;
using UserModule.Application.Features.Authentication.Queries.GetCurrentUser;

namespace UserModuleTests.IntegrationTests.Application.Features.Authentication.Queries;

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

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(user.Id, result.Value.Id);
        Assert.AreEqual(user.FirstName, result.Value.FirstName);
        Assert.AreEqual(user.LastName, result.Value.LastName);
        Assert.AreEqual(user.Email, result.Value.Email);
        Assert.AreEqual(user.UserName, result.Value.UserName);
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

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Unauthorized, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCurrentUserDoesNotExistInDatabase_ReturnsNotFound()
    {
        CurrentUser.UserId = Guid.NewGuid().ToString();

        var result = await CreateHandler().Handle(
            new GetCurrentUserQuery(),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var user = await SeedUserWithPasswordAsync(isActive: true);
        CurrentUser.UserId = user.Id;

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new GetCurrentUserQuery(), cts.Token));
    }
}
