using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.UpdateRole;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Roles.Commands;

[TestClass]
public class UpdateRoleHandlerTests : RoleHandlerTestBase
{
    private UpdateRoleHandler CreateHandler()
        => new(CreateRoleRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenRoleExists_UpdatesAndPersistsTitleAndDescription()
    {
        var role = await SeedRoleAsync(title: UniqueTitle("Old"), description: "Old description");
        var newTitle = UniqueTitle("New");
        const string newDescription = "Updated role description";

        var result = await CreateHandler().Handle(
            role.Id,
            new UpdateRoleCommand(new UpdateRoleDto(newTitle, newDescription)),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .SingleAsync(r => r.Id == role.Id);
        Assert.AreEqual(newTitle, saved.Title);
        Assert.AreEqual(newDescription, saved.Description);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            Guid.NewGuid(),
            new UpdateRoleCommand(new UpdateRoleDto(UniqueTitle("Missing"), "Updated description")),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var originalTitle = UniqueTitle("Orig");
        var role = await SeedRoleAsync(title: originalTitle, description: "Original description");

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                role.Id,
                new UpdateRoleCommand(new UpdateRoleDto(UniqueTitle("New"), "New description")),
                cts.Token));

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .SingleAsync(r => r.Id == role.Id);
        Assert.AreEqual(originalTitle, saved.Title);
    }
}
