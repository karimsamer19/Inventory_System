using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Roles.Commands.DeleteRole;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Commands;

[TestClass]
public class DeleteRoleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenRoleExists_RemovesRoleAndCommits()
    {
        var role = RoleFeatureTestData.CreateRole();
        var repository = new FakeRoleRepository { RoleById = role };
        var commandRepository = new FakeRoleCommandRepository();
        using var cts = new CancellationTokenSource();
        var commitChanges = new FakeCommitChanges();
        var handler = new DeleteRoleHandler(repository, commandRepository, commitChanges);

        var result = await handler.Handle(new DeleteRoleCommand(role.Id), cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreSame(role, commandRepository.RemovedRole);
        Assert.AreEqual(role.Id, repository.RequestedId);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFoundWithoutRemovingOrSaving()
    {
        var repository = new FakeRoleRepository();
        var commandRepository = new FakeRoleCommandRepository();
        var commitChanges = new FakeCommitChanges();
        var handler = new DeleteRoleHandler(repository, commandRepository, commitChanges);

        var result = await handler.Handle(new DeleteRoleCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNull(commandRepository.RemovedRole);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
