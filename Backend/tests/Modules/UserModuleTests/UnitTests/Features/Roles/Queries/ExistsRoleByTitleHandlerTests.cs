using UserModule.Application.Features.Roles.Queries.ExistsRoleByTitle;

namespace UserModuleTests.UnitTests.Features.Roles.Queries;

[TestClass]
public class ExistsRoleByTitleHandlerTests
{
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task Handle_ReturnsRepositoryResult(bool exists)
    {
        const string title = "Inventory Manager";
        var repository = new FakeRoleRepository { TitleExists = exists };
        var handler = new ExistsRoleByTitleHandler(repository);

        var result = await handler.Handle(new ExistsRoleByTitleQuery(title), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(exists, result.Value);
        Assert.AreEqual(title, repository.RequestedTitle);
    }
}
