using UserModule.Application.Features.Permissions.Queries.ExistsByTitle;

namespace Tests.Modules.UserModule.UnitTests.Features.Permissions.Queries;

[TestClass]
public class ExistsByTitleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenTitleIsNotFound_ReturnsTrue()
    {
        const string title = "Read Inventory";
        var repository = new FakePermissionRepository();
        var handler = new ExistsByTitleHandler(repository);

        var result = await handler.Handle(new ExistsPermissionByTitleQuery(title));

        Assert.IsTrue(result);
        Assert.AreEqual(title, repository.RequestedTitle);
    }

    [TestMethod]
    public async Task Handle_WhenTitleIsFound_ReturnsFalse()
    {
        const string title = "Read Inventory";
        var repository = new FakePermissionRepository
        {
            PermissionByTitle = PermissionFeatureTestData.CreatePermission(title)
        };
        var handler = new ExistsByTitleHandler(repository);

        var result = await handler.Handle(new ExistsPermissionByTitleQuery(title));

        Assert.IsFalse(result);
        Assert.AreEqual(title, repository.RequestedTitle);
    }
}
