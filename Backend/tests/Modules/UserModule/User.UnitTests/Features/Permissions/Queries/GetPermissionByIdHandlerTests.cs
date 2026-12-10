using UserModule.Application.Features.Permissions.Queries.GetPermissionById;

namespace Tests.Modules.UserModule.UnitTests.Features.Permissions.Queries;

[TestClass]
public class GetPermissionByIdHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenPermissionExists_ReturnsMappedDetails()
    {
        var permission = PermissionFeatureTestData.CreatePermission();
        var repository = new FakePermissionRepository { PermissionById = permission };
        var handler = new GetPermissionByIdHandler(repository);

        var result = await handler.Handle(new GetPermissionByIdQuery(permission.Id));

        Assert.IsNotNull(result);
        Assert.AreEqual(permission.Id, result.Id);
        Assert.AreEqual(permission.Title, result.Title);
        Assert.AreEqual(permission.Description, result.Description);
        Assert.IsFalse(result.IsAssigned);
        Assert.IsEmpty(result.Roles);
        Assert.AreEqual(permission.Id, repository.RequestedId);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNull()
    {
        var handler = new GetPermissionByIdHandler(new FakePermissionRepository());

        var result = await handler.Handle(new GetPermissionByIdQuery(Guid.NewGuid()));

        Assert.IsNull(result);
    }
}
