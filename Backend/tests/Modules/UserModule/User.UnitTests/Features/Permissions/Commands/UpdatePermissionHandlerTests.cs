using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.Features.Permissions.Commands.UpdatePermission;

namespace Tests.Modules.UserModule.UnitTests.Features.Permissions.Commands;

[TestClass]
public class UpdatePermissionHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenPermissionExists_UpdatesPermissionAndCommits()
    {
        var permission = PermissionFeatureTestData.CreatePermission();
        var repository = new FakePermissionRepository { PermissionById = permission };
        using var cts = new CancellationTokenSource();
        var commitChanges = new FakePermissionCommitChanges();
        var handler = new UpdatePermissionHandler(repository, commitChanges);

        var result = await handler.Handle(
            new UpdatePermissionCommand(
                new UpdatePermissionDto(permission.Id, "Read Stock", "View stock records")),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreEqual("Read Stock", permission.Title);
        Assert.AreEqual("View stock records", permission.Description);
        Assert.AreEqual(permission.Id, repository.RequestedId);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNotFoundWithoutSaving()
    {
        var repository = new FakePermissionRepository();
        var commitChanges = new FakePermissionCommitChanges();
        var handler = new UpdatePermissionHandler(repository, commitChanges);

        var result = await handler.Handle(
            new UpdatePermissionCommand(
                new UpdatePermissionDto(Guid.NewGuid(), "Read Stock", "View stock records")),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
