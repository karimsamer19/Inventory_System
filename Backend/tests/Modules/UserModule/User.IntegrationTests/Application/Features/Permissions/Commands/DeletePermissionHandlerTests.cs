using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Permissions.Commands.DeletePermission;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Permissions.Commands;

[TestClass]
public class DeletePermissionHandlerTests : PermissionHandlerTestBase
{
    private DeletePermissionHandler CreateHandler()
        => new(CreatePermissionRepository(), CreatePermissionCommandRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenPermissionExists_DeletesPermissionFromDatabase()
    {
        var target = await SeedPermissionAsync();
        var other = await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new DeletePermissionCommand(target.Id),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        Assert.IsFalse(await Context.Permissions.AnyAsync(p => p.Id == target.Id));
        Assert.IsTrue(await Context.Permissions.AnyAsync(p => p.Id == other.Id));
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNotFound()
    {
        var existing = await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new DeletePermissionCommand(Guid.NewGuid()),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
        Assert.IsTrue(await Context.Permissions.AnyAsync(p => p.Id == existing.Id));
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var permission = await SeedPermissionAsync();

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new DeletePermissionCommand(permission.Id), cts.Token));

        Context.ChangeTracker.Clear();

        Assert.IsTrue(await Context.Permissions.AnyAsync(p => p.Id == permission.Id));
    }
}
