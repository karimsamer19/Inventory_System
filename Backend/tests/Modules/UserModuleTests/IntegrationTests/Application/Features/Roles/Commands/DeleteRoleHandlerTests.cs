using Microsoft.EntityFrameworkCore;
using Ardalis.Result;
using UserModule.Application.Features.Roles.Commands.DeleteRole;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Commands;

[TestClass]
public class DeleteRoleHandlerTests : RoleHandlerTestBase
{
    private DeleteRoleHandler CreateHandler()
        => new(CreateRoleRepository(), CreateRoleCommandRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenRoleExists_DeletesRoleFromDatabase()
    {
        var target = await SeedRoleAsync();
        var other = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new DeleteRoleCommand(target.Id),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

        Context.ChangeTracker.Clear();

        Assert.IsFalse(await Context.roles.AnyAsync(r => r.Id == target.Id));
        Assert.IsTrue(await Context.roles.AnyAsync(r => r.Id == other.Id));
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var existing = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new DeleteRoleCommand(Guid.NewGuid()),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
        Assert.IsTrue(await Context.roles.AnyAsync(r => r.Id == existing.Id));
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var role = await SeedRoleAsync();

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new DeleteRoleCommand(role.Id), cts.Token));

        Context.ChangeTracker.Clear();

        Assert.IsTrue(await Context.roles.AnyAsync(r => r.Id == role.Id));
    }
}
