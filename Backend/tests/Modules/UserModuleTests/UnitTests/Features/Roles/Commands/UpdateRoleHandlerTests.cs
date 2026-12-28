using Ardalis.Result;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.UpdateRole;

namespace UserModuleTests.UnitTests.Features.Roles.Commands;

[TestClass]
public class UpdateRoleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenRoleExists_UpdatesRoleAndCommits()
    {
        var role = RoleFeatureTestData.CreateRole();
        var repository = new FakeRoleRepository { RoleById = role };
        using var cts = new CancellationTokenSource();
        var commitChanges = new FakeCommitChanges();
        var handler = new UpdateRoleHandler(repository, commitChanges);

        var command = new UpdateRoleCommand(
            role.Id,
            new UpdateRoleDto("Inventory Manager", "Manage inventory"));

        var result = await handler.Handle(command, cts.Token);

        Assert.AreEqual(ResultStatus.Ok, result.Status);
        Assert.AreEqual("Inventory Manager", role.Title);
        Assert.AreEqual("Manage inventory", role.Description);
        Assert.AreEqual(role.Id, repository.RequestedId);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFoundWithoutSaving()
    {
        var repository = new FakeRoleRepository();
        var commitChanges = new FakeCommitChanges();
        var handler = new UpdateRoleHandler(repository, commitChanges);

        var result = await handler.Handle(
            new UpdateRoleCommand(Guid.NewGuid(), new UpdateRoleDto("Inventory Manager", "Manage inventory")),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
