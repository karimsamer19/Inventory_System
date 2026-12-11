using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.RemovePermissionToRole;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Roles.Commands;

[TestClass]
public class RemovePermissionToRoleHandlerTests : RoleHandlerTestBase
{
    private RemovePermissionToRoleHandler CreateHandler()
        => new(CreateRoleRepository(), CreatePermissionRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenPermissionIsAssignedToRole_RemovesPermissionAndPersists()
    {
        var targetPermission = await SeedPermissionAsync();
        var keptPermission = await SeedPermissionAsync();
        var role = await SeedRoleAsync(permissionIds: [targetPermission.Id, keptPermission.Id]);

        var result = await CreateHandler().Handle(
            new RemovePermissionToRoleCommand(
                new RemovePermissionToRoleDto(role.Id, targetPermission.Id)),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .Include(r => r.RolePermissions)
            .SingleAsync(r => r.Id == role.Id);

        Assert.HasCount(1, saved.RolePermissions);
        Assert.AreEqual(keptPermission.Id, saved.RolePermissions.Single().PermissionId);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var permission = await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new RemovePermissionToRoleCommand(
                new RemovePermissionToRoleDto(Guid.NewGuid(), permission.Id)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNotFound()
    {
        var role = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new RemovePermissionToRoleCommand(
                new RemovePermissionToRoleDto(role.Id, Guid.NewGuid())),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionIsNotAssignedToRole_ReturnsConflict()
    {
        var role = await SeedRoleAsync();
        var unassignedPermission = await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new RemovePermissionToRoleCommand(
                new RemovePermissionToRoleDto(role.Id, unassignedPermission.Id)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var permission = await SeedPermissionAsync();
        var role = await SeedRoleAsync(permissionIds: permission.Id);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                new RemovePermissionToRoleCommand(
                    new RemovePermissionToRoleDto(role.Id, permission.Id)),
                cts.Token));
    }
}
