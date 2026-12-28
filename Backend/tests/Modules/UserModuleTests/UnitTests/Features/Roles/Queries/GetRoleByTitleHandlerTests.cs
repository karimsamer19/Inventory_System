using Ardalis.Result;
using UserModule.Application.Features.Roles.Queries.GetRoleByTitle;

namespace UserModuleTests.UnitTests.Features.Roles.Queries;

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

        var result = await handler.Handle(new GetRoleByTitleQuery(title), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(role.Id, result.Value.Id);
        Assert.AreEqual(title, result.Value.Title);
        Assert.AreEqual(role.Description, result.Value.Description);
        Assert.AreEqual(title, repository.RequestedTitle);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var handler = new GetRoleByTitleHandler(new FakeRoleRepository());

        var result = await handler.Handle(new GetRoleByTitleQuery("Missing Role"), CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }
}
