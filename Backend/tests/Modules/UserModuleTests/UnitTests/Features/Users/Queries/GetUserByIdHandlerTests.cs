using Ardalis.Result;
using UserModule.Application.Features.Users.Queries.GetUserById;

namespace UserModuleTests.UnitTests.Features.Users.Queries;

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

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(user.Id, result.Value.Id);
        Assert.AreEqual(user.UserName, result.Value.UserName);
        Assert.AreEqual(user.Email, result.Value.Email);
        Assert.AreEqual("Suspended", result.Value.Status);
        Assert.AreEqual(user.Id, repository.RequestedId);
        Assert.AreEqual(cts.Token, repository.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var handler = new GetUserByIdHandler(new FakeUserRepository());

        var result = await handler.Handle(new GetUserByIdQuery("missing-user"), CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsFalse(result.IsSuccess);
    }
}
