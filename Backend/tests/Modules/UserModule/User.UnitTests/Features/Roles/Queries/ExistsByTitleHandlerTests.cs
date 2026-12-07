using UserModule.Application.Features.Roles.Queries.ExistsByTitle;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Queries;

[TestClass]
public class ExistsByTitleHandlerTests
{
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task Handle_ReturnsRepositoryResult(bool exists)
    {
        const string title = "Inventory Manager";
        var repository = new FakeRoleRepository { TitleExists = exists };
        var handler = new ExistsByTitleHandler(repository);

        var result = await handler.Handle(new ExistsByTitleQuery(title));

        Assert.AreEqual(exists, result);
        Assert.AreEqual(title, repository.RequestedTitle);
    }
}
