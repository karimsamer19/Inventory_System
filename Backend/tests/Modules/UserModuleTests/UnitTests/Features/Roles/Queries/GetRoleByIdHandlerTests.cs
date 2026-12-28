using Ardalis.Result;
using UserModule.Application.Features.Roles.Queries.GetRoleById;

namespace UserModuleTests.UnitTests.Features.Roles.Queries;

[TestClass]
public class GetRoleByIdHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenRoleExists_ReturnsMappedRole()
    {
        var role = RoleFeatureTestData.CreateRole();
        var repository = new FakeRoleRepository { RoleById = role };
        var handler = new GetRoleByIdHandler(repository);

        var result = await handler.Handle(new GetRoleByIdQuery(role.Id), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(role.Id, result.Value.Id);
        Assert.AreEqual(role.Title, result.Value.Title);
        Assert.AreEqual(role.Description, result.Value.Description);
        Assert.AreEqual("Inactive", result.Value.Status);
        Assert.AreEqual(role.Id, repository.RequestedId);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var handler = new GetRoleByIdHandler(new FakeRoleRepository());

        var result = await handler.Handle(new GetRoleByIdQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }
}
