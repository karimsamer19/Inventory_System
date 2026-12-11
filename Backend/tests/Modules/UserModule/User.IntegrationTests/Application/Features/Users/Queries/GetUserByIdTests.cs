using UserModule.Application.Features.Users.Queries.GetUserById;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Users.Queries;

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

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.Id);
        Assert.AreEqual(user.UserName, result.UserName);
        Assert.AreEqual(user.Email, result.Email);
        Assert.AreEqual(user.FirstName, result.FirstName);
        Assert.AreEqual(user.LastName, result.LastName);
        Assert.AreEqual("Active", result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenMultipleUsersExist_ReturnsOnlyMatchingUser()
    {
        await SeedUserAsync();
        var target = await SeedUserAsync();

        var result = await CreateHandler().Handle(
            new GetUserByIdQuery(target.Id),
            CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.AreEqual(target.Id, result.Id);
        Assert.AreEqual(target.Email, result.Email);
        Assert.AreEqual("Suspended", result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNull()
    {
        var result = await CreateHandler().Handle(
            new GetUserByIdQuery("missing-user-id"),
            CancellationToken.None);

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var user = await SeedUserAsync();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new GetUserByIdQuery(user.Id), cts.Token));
    }
}
