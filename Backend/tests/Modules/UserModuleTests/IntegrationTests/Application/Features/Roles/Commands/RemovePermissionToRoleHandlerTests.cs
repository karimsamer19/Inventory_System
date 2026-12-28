using Microsoft.EntityFrameworkCore;
using UserModule.Application.Authorization;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.RemovePermissionToRole;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Commands;

[TestClass]
public class RemovePermissionToRoleHandlerTests : RoleHandlerTestBase
{
    private RemovePermissionToRoleHandler CreateHandler()
        => new(CreateRoleRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenPermissionIsAssignedToRole_RemovesPermissionAndPersists()
    {
        var role = await SeedRoleAsync(permissions: [UserPermissions.UsersView, UserPermissions.UsersCreate]);

        var result = await CreateHandler().Handle(
            new RemovePermissionToRoleCommand(
                new RemovePermissionToRoleDto(role.Id, UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .SingleAsync(r => r.Id == role.Id);

        Assert.HasCount(1, saved.Permissions);
        Assert.AreEqual(UserPermissions.UsersCreate, saved.Permissions.Single());
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            new RemovePermissionToRoleCommand(
                new RemovePermissionToRoleDto(Guid.NewGuid(), UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionIsNotAssignedToRole_ReturnsConflict()
    {
        var role = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new RemovePermissionToRoleCommand(
                new RemovePermissionToRoleDto(role.Id, UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var role = await SeedRoleAsync(permissions: UserPermissions.UsersView);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                new RemovePermissionToRoleCommand(
                    new RemovePermissionToRoleDto(role.Id, UserPermissions.UsersView)),
                cts.Token));
    }
}
