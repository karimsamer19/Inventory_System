using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.UpdateRole;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Commands;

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
            new UpdateRoleDto("Inventory Manager", "Manage inventory"));

        var result = await handler.Handle(Guid.NewGuid(), command, cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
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

        var result = await handler.Handle(Guid.NewGuid(),
            new UpdateRoleCommand(new UpdateRoleDto("Inventory Manager", "Manage inventory")),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
