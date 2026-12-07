using UserModule.Application.Features.Users.Queries.GetUserByEmail;

namespace Tests.Modules.UserModule.UnitTests.Features.Users.Queries;

[TestClass]
public class GetUserByEmailHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenUserExists_ReturnsMappedDetails()
    {
        const string email = "lookup@example.com";
        var user = UserFeatureTestData.CreateUser(email);
        var repository = new FakeUserRepository { UserByEmail = user };
        var handler = new GetUserbyEmailHandler(repository);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(new GetUserByEmailQuery(email), cts.Token);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.Id);
        Assert.AreEqual(email, result.Email);
        Assert.AreEqual("Suspended", result.Status);
        Assert.AreEqual(email, repository.RequestedEmail);
        Assert.AreEqual(cts.Token, repository.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNull()
    {
        var handler = new GetUserbyEmailHandler(new FakeUserRepository());

        var result = await handler.Handle(
            new GetUserByEmailQuery("missing@example.com"),
            CancellationToken.None);

        Assert.IsNull(result);
    }
}
