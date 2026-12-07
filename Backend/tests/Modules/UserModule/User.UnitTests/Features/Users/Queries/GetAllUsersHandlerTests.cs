using UserModule.Application.Features.Users.Queries.GetAllUsers;

namespace Tests.Modules.UserModule.UnitTests.Features.Users.Queries;

[TestClass]
public class GetAllUsersHandlerTests
{
    [TestMethod]
    public async Task Handle_ReturnsMappedUsers()
    {
        var first = UserFeatureTestData.CreateUser("first@example.com");
        var second = UserFeatureTestData.CreateUser("second@example.com");
        var repository = new FakeUserRepository { Users = [first, second] };
        var handler = new GetAllUsersHandler(repository);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(cts.Token);

        Assert.HasCount(2, result);
        Assert.AreEqual(first.Id, result[0].Id);
        Assert.AreEqual(first.Email, result[0].Email);
        Assert.AreEqual(second.Id, result[1].Id);
        Assert.AreEqual(second.Email, result[1].Email);
        Assert.AreEqual(cts.Token, repository.LastCancellationToken);
    }
}
