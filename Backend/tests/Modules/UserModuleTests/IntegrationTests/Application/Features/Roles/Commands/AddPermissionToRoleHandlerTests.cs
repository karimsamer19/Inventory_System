using BuildingBlocks.Application.Authorization;
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Authorization;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.AddPermissionToRole;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Commands;

[TestClass]
public class AddPermissionToRoleHandlerTests : RoleHandlerTestBase
{
    private AddPermissionToRoleHandler CreateHandler()
        => new(CreateRoleRepository(), [new UserPermissionProvider()], CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenRoleAndPermissionExist_AssignsPermissionAndPersists()
    {
        var role = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .SingleAsync(r => r.Id == role.Id);

        Assert.HasCount(1, saved.Permissions);
        Assert.AreEqual(UserPermissions.UsersView, saved.Permissions.Single());
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(Guid.NewGuid(), UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsFailed()
    {
        var role = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, "unknown.permission")),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionAlreadyAssigned_ReturnsConflict()
    {
        var role = await SeedRoleAsync(permissions: UserPermissions.UsersView);

        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var role = await SeedRoleAsync();

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, UserPermissions.UsersView)),
                cts.Token));
    }
}
