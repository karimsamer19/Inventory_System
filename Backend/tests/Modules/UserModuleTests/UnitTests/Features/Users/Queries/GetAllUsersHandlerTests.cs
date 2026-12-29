using Ardalis.Result;
using UserModule.Application.Features.Users.Queries.GetAllUsers;

namespace UserModuleTests.UnitTests.Features.Users.Queries;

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

        var result = await handler.Handle(new GetAllUsersQuery(), cts.Token);

        Assert.AreEqual(ResultStatus.Ok, result.Status);
        Assert.IsNotNull(result.Value);
        Assert.HasCount(2, result.Value);
        Assert.AreEqual(first.Id, result.Value[0].Id);
        Assert.AreEqual(first.Email, result.Value[0].Email);
        Assert.AreEqual(second.Id, result.Value[1].Id);
        Assert.AreEqual(second.Email, result.Value[1].Email);
        Assert.AreEqual(cts.Token, repository.LastCancellationToken);
    }
}
