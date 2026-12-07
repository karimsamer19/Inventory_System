using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Permissions.Commands.DeletePermission;

namespace Tests.Modules.UserModule.UnitTests.Features.Permissions.Commands;

[TestClass]
public class DeletePermissionHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenPermissionExists_RemovesPermissionAndCommits()
    {
        var permission = PermissionFeatureTestData.CreatePermission();
        var repository = new FakePermissionRepository { PermissionById = permission };
        var commandRepository = new FakePermissionCommandRepository();
        using var cts = new CancellationTokenSource();
        var commitChanges = new FakePermissionCommitChanges();
        var handler = new DeletePermissionHandler(repository, commandRepository, commitChanges);

        var result = await handler.Handle(new DeletePermissionCommand(permission.Id), cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreSame(permission, commandRepository.RemovedPermission);
        Assert.AreEqual(permission.Id, repository.RequestedId);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNotFoundWithoutRemovingOrSaving()
    {
        var repository = new FakePermissionRepository();
        var commandRepository = new FakePermissionCommandRepository();
        var commitChanges = new FakePermissionCommitChanges();
        var handler = new DeletePermissionHandler(repository, commandRepository, commitChanges);

        var result = await handler.Handle(
            new DeletePermissionCommand(Guid.NewGuid()),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNull(commandRepository.RemovedPermission);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
