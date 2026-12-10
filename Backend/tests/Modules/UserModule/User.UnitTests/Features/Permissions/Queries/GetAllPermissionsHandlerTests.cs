using UserModule.Application.Features.Permissions.Queries.GetAllPermissions;

namespace Tests.Modules.UserModule.UnitTests.Features.Permissions.Queries;

[TestClass]
public class GetAllPermissionsHandlerTests
{
    [TestMethod]
    public async Task Handle_ReturnsMappedPermissions()
    {
        var first = PermissionFeatureTestData.CreatePermission("Read Inventory", "View inventory records");
        var second = PermissionFeatureTestData.CreatePermission("Edit Inventory", "Change inventory records");
        var repository = new FakePermissionRepository { Permissions = [first, second] };
        var handler = new GetAllPermissionsHandler(repository);

        var result = await handler.Handle(new GetAllPermissionsQuery(), CancellationToken.None);

        Assert.HasCount(2, result);
        Assert.AreEqual(first.Id, result[0].Id);
        Assert.AreEqual(first.Title, result[0].Title);
        Assert.AreEqual(second.Id, result[1].Id);
        Assert.AreEqual(second.Title, result[1].Title);
    }
}
