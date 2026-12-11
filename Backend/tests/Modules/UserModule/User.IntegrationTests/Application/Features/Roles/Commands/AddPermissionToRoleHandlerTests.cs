using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.AddPermissionToRole;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Roles.Commands;

[TestClass]
public class AddPermissionToRoleHandlerTests : RoleHandlerTestBase
{
    private AddPermissionToRoleHandler CreateHandler()
        => new(CreateRoleRepository(), CreatePermissionRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenRoleAndPermissionExist_AssignsPermissionAndPersists()
    {
        var role = await SeedRoleAsync();
        var permission = await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, permission.Id)),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .Include(r => r.RolePermissions)
            .SingleAsync(r => r.Id == role.Id);

        Assert.HasCount(1, saved.RolePermissions);
        Assert.AreEqual(permission.Id, saved.RolePermissions.Single().PermissionId);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var permission = await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(Guid.NewGuid(), permission.Id)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNotFound()
    {
        var role = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, Guid.NewGuid())),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionAlreadyAssigned_ReturnsConflict()
    {
        var permission = await SeedPermissionAsync();
        var role = await SeedRoleAsync(permissionIds: permission.Id);

        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, permission.Id)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var role = await SeedRoleAsync();
        var permission = await SeedPermissionAsync();

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, permission.Id)),
                cts.Token));
    }
}
