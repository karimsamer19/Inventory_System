using UserModule.Application.Features.Permissions.Queries.GetByTitle;

namespace Tests.Modules.UserModule.UnitTests.Features.Permissions.Queries;

[TestClass]
public class GetByTitleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenPermissionExists_ReturnsMappedDetails()
    {
        const string title = "Read Inventory";
        var permission = PermissionFeatureTestData.CreatePermission(title);
        var repository = new FakePermissionRepository { PermissionByTitle = permission };
        var handler = new GetByTitleHandler(repository);

        var result = await handler.Handle(new GetTitleQuery(title));

        Assert.IsNotNull(result);
        Assert.AreEqual(permission.Id, result.Id);
        Assert.AreEqual(title, result.Title);
        Assert.AreEqual(permission.Description, result.Description);
        Assert.IsFalse(result.IsAssigned);
        Assert.IsEmpty(result.Roles);
        Assert.AreEqual(title, repository.RequestedTitle);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNull()
    {
        var handler = new GetByTitleHandler(new FakePermissionRepository());

        var result = await handler.Handle(new GetTitleQuery("Missing Permission"));

        Assert.IsNull(result);
    }
}
