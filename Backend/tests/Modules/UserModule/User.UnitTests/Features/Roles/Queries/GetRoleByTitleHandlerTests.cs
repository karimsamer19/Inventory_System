using UserModule.Application.Features.Roles.Queries.GetRoleByTitle;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Queries;

[TestClass]
public class GetRoleByTitleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenRoleExists_ReturnsMappedRole()
    {
        const string title = "Inventory Manager";
        var role = RoleFeatureTestData.CreateRole(title);
        var repository = new FakeRoleRepository { RoleByTitle = role };
        var handler = new GetRoleByTitleHandler(repository);

        var result = await handler.Handle(new GetRoleByTitleQuery(title));

        Assert.IsNotNull(result);
        Assert.AreEqual(role.Id, result.Id);
        Assert.AreEqual(title, result.Title);
        Assert.AreEqual(role.Description, result.Description);
        Assert.AreEqual(title, repository.RequestedTitle);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNull()
    {
        var handler = new GetRoleByTitleHandler(new FakeRoleRepository());

        var result = await handler.Handle(new GetRoleByTitleQuery("Missing Role"));

        Assert.IsNull(result);
    }
}
