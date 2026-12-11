using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.Features.Permissions.Commands.UpdatePermission;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Permissions.Commands;

[TestClass]
public class UpdatePermissionHandlerTests : PermissionHandlerTestBase
{
    private UpdatePermissionHandler CreateHandler()
        => new(CreatePermissionRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenPermissionExists_UpdatesAndPersistsTitleAndDescription()
    {
        var permission = await SeedPermissionAsync(
            title: UniqueTitle("Old"),
            description: "Old permission description");
        var newTitle = UniqueTitle("Updated");
        const string newDescription = "Updated permission description";

        var result = await CreateHandler().Handle(
            permission.Id,
            new UpdatePermissionCommand(new UpdatePermissionDto(newTitle, newDescription)),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Permissions.AsNoTracking()
            .SingleAsync(p => p.Id == permission.Id);

        Assert.AreEqual(newTitle, saved.Title);
        Assert.AreEqual(newDescription, saved.Description);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            Guid.NewGuid(),
            new UpdatePermissionCommand(
                new UpdatePermissionDto(UniqueTitle("Missing"), "Updated description")),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var originalTitle = UniqueTitle("Orig");
        var permission = await SeedPermissionAsync(title: originalTitle);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                permission.Id,
                new UpdatePermissionCommand(
                    new UpdatePermissionDto(UniqueTitle("New"), "New description")),
                cts.Token));

        Context.ChangeTracker.Clear();

        var saved = await Context.Permissions.AsNoTracking()
            .SingleAsync(p => p.Id == permission.Id);
        Assert.AreEqual(originalTitle, saved.Title);
    }
}
