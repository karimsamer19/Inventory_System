using BuildingBlocks.Application.Authorization;
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Authorization;
using Ardalis.Result;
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

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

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

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsFailed()
    {
        var role = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, "unknown.permission")),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Invalid, result.Status);
        Assert.IsNotEmpty(result.ValidationErrors);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionAlreadyAssigned_ReturnsConflict()
    {
        var role = await SeedRoleAsync(permissions: UserPermissions.UsersView);

        var result = await CreateHandler().Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Conflict, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var role = await SeedRoleAsync();

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(
                new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, UserPermissions.UsersView)),
                cts.Token));
    }
}
