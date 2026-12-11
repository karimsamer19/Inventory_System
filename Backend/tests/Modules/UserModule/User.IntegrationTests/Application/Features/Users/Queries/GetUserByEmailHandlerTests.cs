using Tests.Modules.UserModule.IntegrationTests.Data;
using UserModule.Application.Features.Users.Queries.GetUserByEmail;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Users.Queries;

[TestClass]
public class GetUserByEmailHandlerTests : UserHandlerTestBase
{
    private GetUserbyEmailHandler CreateHandler()
        => new(CreateUserRepository());

    [TestMethod]
    public async Task Handle_WhenUserExists_ReturnsMappedUserDetails()
    {
        var email = UserTestData.UniqueEmail();
        var user = await SeedUserAsync(isActive: true, email: email);

        var result = await CreateHandler().Handle(
            new GetUserByEmailQuery(email),
            CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.Id);
        Assert.AreEqual(user.UserName, result.UserName);
        Assert.AreEqual(email, result.Email);
        Assert.AreEqual(user.FirstName, result.FirstName);
        Assert.AreEqual(user.LastName, result.LastName);
        Assert.AreEqual("Active", result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenEmailDiffersInCase_ReturnsMatchingUser()
    {
        var email = $"MixedCase_{Guid.NewGuid():N}@Example.com";
        var user = await SeedUserAsync(email: email);

        var result = await CreateHandler().Handle(
            new GetUserByEmailQuery(email.ToLowerInvariant()),
            CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.Id);
        Assert.AreEqual(email, result.Email);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNull()
    {
        await SeedUserAsync();

        var result = await CreateHandler().Handle(
            new GetUserByEmailQuery(UserTestData.UniqueEmail()),
            CancellationToken.None);

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var email = UserTestData.UniqueEmail();
        await SeedUserAsync(email: email);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new GetUserByEmailQuery(email), cts.Token));
    }
}
