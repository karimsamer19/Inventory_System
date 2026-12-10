using UserModule.Application.Features.Roles.Queries.GetAllRoles;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Queries;

[TestClass]
public class GetAllRolesHandlerTests
{
    [TestMethod]
    public async Task Handle_ReturnsMappedRoles()
    {
        var first = RoleFeatureTestData.CreateRole("Administrator", "Manage everything");
        var second = RoleFeatureTestData.CreateRole("Inventory Manager", "Manage inventory");
        second.Activate();
        var repository = new FakeRoleRepository { Roles = [first, second] };
        using var cts = new CancellationTokenSource();
        var handler = new GetAllRolesHandler(repository);

        var result = (await handler.Handle(new GetAllRolesQuery(), cts.Token)).ToArray();

        Assert.HasCount(2, result);
        Assert.AreEqual(first.Id, result[0].Id);
        Assert.AreEqual("Administrator", result[0].Title);
        Assert.AreEqual("Inactive", result[0].Status);
        Assert.AreEqual(second.Id, result[1].Id);
        Assert.AreEqual("Inventory Manager", result[1].Title);
        Assert.AreEqual("Active", result[1].Status);
        Assert.AreEqual(cts.Token, repository.LastCancellationToken);
    }
}
