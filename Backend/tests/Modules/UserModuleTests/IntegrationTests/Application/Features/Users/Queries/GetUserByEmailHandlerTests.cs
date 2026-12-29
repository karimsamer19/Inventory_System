using UserModuleTests.Data;
using Ardalis.Result;
using UserModule.Application.Features.Users.Queries.GetUserByEmail;

namespace UserModuleTests.IntegrationTests.Application.Features.Users.Queries;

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

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(user.Id, result.Value.Id);
        Assert.AreEqual(user.UserName, result.Value.UserName);
        Assert.AreEqual(email, result.Value.Email);
        Assert.AreEqual(user.FirstName, result.Value.FirstName);
        Assert.AreEqual(user.LastName, result.Value.LastName);
        Assert.AreEqual("Active", result.Value.Status);
    }

    [TestMethod]
    public async Task Handle_WhenEmailDiffersInCase_ReturnsMatchingUser()
    {
        var email = $"MixedCase_{Guid.NewGuid():N}@Example.com";
        var user = await SeedUserAsync(email: email);

        var result = await CreateHandler().Handle(
            new GetUserByEmailQuery(email.ToLowerInvariant()),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(user.Id, result.Value.Id);
        Assert.AreEqual(email, result.Value.Email);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        await SeedUserAsync();

        var result = await CreateHandler().Handle(
            new GetUserByEmailQuery(UserTestData.UniqueEmail()),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsFalse(result.IsSuccess);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var email = UserTestData.UniqueEmail();
        await SeedUserAsync(email: email);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new GetUserByEmailQuery(email), cts.Token));
    }
}
