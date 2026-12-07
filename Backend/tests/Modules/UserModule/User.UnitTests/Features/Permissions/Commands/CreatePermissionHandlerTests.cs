using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.Features.Permissions.Commands.CreatePermission;

namespace Tests.Modules.UserModule.UnitTests.Features.Permissions.Commands;

[TestClass]
public class CreatePermissionHandlerTests
{
    [TestMethod]
    public async Task Handle_AddsMappedPermissionAndReturnsSuccess()
    {
        var repository = new FakePermissionCommandRepository();
        using var cts = new CancellationTokenSource();
        var commitChanges = new FakePermissionCommitChanges();
        var handler = new CreatePermissionHandler(repository, commitChanges);

        var result = await handler.Handle(
            new CreatePermissionCommand(
                new CreatePermissionDto("Read Inventory", "View inventory records")),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.IsNotNull(repository.AddedPermission);
        Assert.AreEqual("Read Inventory", repository.AddedPermission.Title);
        Assert.AreEqual("View inventory records", repository.AddedPermission.Description);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenSaveReturnsZero_ReturnsFailed()
    {
        var repository = new FakePermissionCommandRepository();
        var commitChanges = new FakePermissionCommitChanges { Result = 0 };
        var handler = new CreatePermissionHandler(repository, commitChanges);

        var result = await handler.Handle(
            new CreatePermissionCommand(
                new CreatePermissionDto("Read Inventory", "View inventory records")),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
    }
}
