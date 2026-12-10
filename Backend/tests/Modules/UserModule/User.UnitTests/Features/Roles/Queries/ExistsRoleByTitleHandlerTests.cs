using UserModule.Application.Features.Roles.Queries.ExistsRoleByTitle;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Queries;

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

        var result = await handler.Handle(new ExistsRoleByTitleQuery(title));

        Assert.AreEqual(exists, result);
        Assert.AreEqual(title, repository.RequestedTitle);
    }
}
