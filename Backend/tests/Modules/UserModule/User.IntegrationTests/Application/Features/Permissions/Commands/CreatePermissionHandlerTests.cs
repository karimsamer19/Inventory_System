using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.Features.Permissions.Commands.CreatePermission;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Permissions.Commands;

[TestClass]
public class CreatePermissionHandlerTests : PermissionHandlerTestBase
{
    private CreatePermissionHandler CreateHandler()
        => new(CreatePermissionCommandRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenCommandIsValid_CreatesAndPersistsPermission()
    {
        var title = UniqueTitle("Create");
        var dto = new CreatePermissionDto(title, "Can create inventory items");

        var result = await CreateHandler().Handle(
            new CreatePermissionCommand(dto),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Permissions.AsNoTracking()
            .SingleOrDefaultAsync(p => p.Title == title);

        Assert.IsNotNull(saved);
        Assert.AreEqual(title, saved.Title);
        Assert.AreEqual("Can create inventory items", saved.Description);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var title = UniqueTitle("Cancelled");
        var dto = new CreatePermissionDto(title, "Should not persist");

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new CreatePermissionCommand(dto), cts.Token));

        var exists = await Context.Permissions.AnyAsync(p => p.Title == title);
        Assert.IsFalse(exists);
    }
}
