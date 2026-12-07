using UserModule.Application.Features.Users.Queries.GetUserById;

namespace Tests.Modules.UserModule.UnitTests.Features.Users.Queries;

[TestClass]
public class GetUserByIdHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenUserExists_ReturnsMappedDetails()
    {
        var user = UserFeatureTestData.CreateUser();
        var repository = new FakeUserRepository { UserById = user };
        var handler = new GetUserByIdHandler(repository);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(new GetUserByIdQuery(user.Id), cts.Token);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.Id);
        Assert.AreEqual(user.UserName, result.UserName);
        Assert.AreEqual(user.Email, result.Email);
        Assert.AreEqual("Suspended", result.Status);
        Assert.AreEqual(user.Id, repository.RequestedId);
        Assert.AreEqual(cts.Token, repository.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNull()
    {
        var handler = new GetUserByIdHandler(new FakeUserRepository());

        var result = await handler.Handle(new GetUserByIdQuery("missing-user"), CancellationToken.None);

        Assert.IsNull(result);
    }
}
