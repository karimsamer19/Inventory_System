using Ardalis.Result;
using UserModule.Application.Features.Users.Queries.CheckUserEmailExists;

namespace UserModuleTests.UnitTests.Features.Users.Queries;

[TestClass]
public class CheckUserEmailExistsHandlerTests
{
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task Handle_ReturnsRepositoryResult(bool exists)
    {
        const string email = "lookup@example.com";
        var repository = new FakeUserRepository { EmailExists = exists };
        var handler = new CheckUserEmailExistsHandler(repository);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(new CheckUserEmailExistsQuery(email), cts.Token);

        Assert.AreEqual(ResultStatus.Ok, result.Status);
        Assert.AreEqual(exists, result.Value);
        Assert.AreEqual(email, repository.RequestedEmail);
        Assert.AreEqual(cts.Token, repository.LastCancellationToken);
    }
}
