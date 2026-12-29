using Ardalis.Result;
using UserModule.Application.Features.Users.Queries.GetUserById;

namespace UserModuleTests.IntegrationTests.Application.Features.Users.Queries;

[TestClass]
public class GetUserByIdTests : UserHandlerTestBase
{
    private GetUserByIdHandler CreateHandler()
        => new(CreateUserRepository());

    [TestMethod]
    public async Task Handle_WhenUserExists_ReturnsMappedUserDetails()
    {
        var user = await SeedUserAsync(isActive: true);

        var result = await CreateHandler().Handle(
            new GetUserByIdQuery(user.Id),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(user.Id, result.Value.Id);
        Assert.AreEqual(user.UserName, result.Value.UserName);
        Assert.AreEqual(user.Email, result.Value.Email);
        Assert.AreEqual(user.FirstName, result.Value.FirstName);
        Assert.AreEqual(user.LastName, result.Value.LastName);
        Assert.AreEqual("Active", result.Value.Status);
    }

    [TestMethod]
    public async Task Handle_WhenMultipleUsersExist_ReturnsOnlyMatchingUser()
    {
        await SeedUserAsync();
        var target = await SeedUserAsync();

        var result = await CreateHandler().Handle(
            new GetUserByIdQuery(target.Id),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(target.Id, result.Value.Id);
        Assert.AreEqual(target.Email, result.Value.Email);
        Assert.AreEqual("Suspended", result.Value.Status);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            new GetUserByIdQuery("missing-user-id"),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsFalse(result.IsSuccess);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var user = await SeedUserAsync();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new GetUserByIdQuery(user.Id), cts.Token));
    }
}
