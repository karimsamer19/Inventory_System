using Ardalis.Result;
using UserModule.Application.Features.Users.Queries.GetUserByEmail;

namespace UserModuleTests.UnitTests.Features.Users.Queries;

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

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(user.Id, result.Value.Id);
        Assert.AreEqual(email, result.Value.Email);
        Assert.AreEqual("Suspended", result.Value.Status);
        Assert.AreEqual(email, repository.RequestedEmail);
        Assert.AreEqual(cts.Token, repository.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var handler = new GetUserbyEmailHandler(new FakeUserRepository());

        var result = await handler.Handle(
            new GetUserByEmailQuery("missing@example.com"),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsFalse(result.IsSuccess);
    }
}
