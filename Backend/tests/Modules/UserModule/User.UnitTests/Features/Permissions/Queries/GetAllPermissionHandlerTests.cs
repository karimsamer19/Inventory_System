using UserModule.Application.Features.Permissions.Queries.GetAllPermissions;

namespace Tests.Modules.UserModule.UnitTests.Features.Permissions.Queries;

[TestClass]
public class GetAllPermissionHandlerTests
{
    [TestMethod]
    public async Task Handle_ReturnsMappedPermissions()
    {
        var first = PermissionFeatureTestData.CreatePermission("Read Inventory", "View inventory records");
        var second = PermissionFeatureTestData.CreatePermission("Edit Inventory", "Change inventory records");
        var repository = new FakePermissionRepository { Permissions = [first, second] };
        var handler = new GetAllPermissionHandler(repository);

        var result = await handler.Handle(CancellationToken.None);

        Assert.HasCount(2, result);
        Assert.AreEqual(first.Id, result[0].Id);
        Assert.AreEqual(first.Title, result[0].Title);
        Assert.AreEqual(second.Id, result[1].Id);
        Assert.AreEqual(second.Title, result[1].Title);
    }
}
