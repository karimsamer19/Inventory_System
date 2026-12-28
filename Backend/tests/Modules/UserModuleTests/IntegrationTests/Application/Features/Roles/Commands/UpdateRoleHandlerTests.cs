using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.UpdateRole;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Commands;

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
            new UpdateRoleCommand(role.Id, new UpdateRoleDto(newTitle, newDescription)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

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
            new UpdateRoleCommand(Guid.NewGuid(), new UpdateRoleDto(UniqueTitle("Missing"), "Updated description")),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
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
            async () => await CreateHandler().Handle(
                new UpdateRoleCommand(role.Id, new UpdateRoleDto(UniqueTitle("New"), "New description")),
                cts.Token));

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .SingleAsync(r => r.Id == role.Id);
        Assert.AreEqual(originalTitle, saved.Title);
    }
}
