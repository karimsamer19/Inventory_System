using UserModule.Application.Features.Roles.Queries.GetRoleById;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Queries;

[TestClass]
public class GetRoleByIdHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenRoleExists_ReturnsMappedRole()
    {
        var role = RoleFeatureTestData.CreateRole();
        var repository = new FakeRoleRepository { RoleById = role };
        var handler = new GetRoleByIdHandler(repository);

        var result = await handler.Handle(new GetRoleByIdQuery(role.Id));

        Assert.IsNotNull(result);
        Assert.AreEqual(role.Id, result.Id);
        Assert.AreEqual(role.Title, result.Title);
        Assert.AreEqual(role.Description, result.Description);
        Assert.AreEqual("Inactive", result.Status);
        Assert.AreEqual(role.Id, repository.RequestedId);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNull()
    {
        var handler = new GetRoleByIdHandler(new FakeRoleRepository());

        var result = await handler.Handle(new GetRoleByIdQuery(Guid.NewGuid()));

        Assert.IsNull(result);
    }
}
