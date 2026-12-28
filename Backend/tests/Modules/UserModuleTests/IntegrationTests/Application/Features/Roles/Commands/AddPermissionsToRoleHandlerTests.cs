using Microsoft.EntityFrameworkCore;
using UserModule.Application.Authorization;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Commands;

[TestClass]
public class AddPermissionsToRoleHandlerTests : RoleHandlerTestBase
{
    private AddPermissionsToRoleHandler CreateHandler()
        => new(CreateRoleRepository(), [new UserPermissionProvider()], CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenAllPermissionsAreValid_AssignsAllPermissionsAndPersists()
    {
        var role = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionsToRoleCommand(role.Id, [UserPermissions.UsersView, UserPermissions.UsersCreate]),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .SingleAsync(r => r.Id == role.Id);

        Assert.HasCount(2, saved.Permissions);
        CollectionAssert.AreEquivalent(
            new[] { UserPermissions.UsersView, UserPermissions.UsersCreate },
            saved.Permissions.ToArray());
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            new AddPermissionsToRoleCommand(Guid.NewGuid(), [UserPermissions.UsersView]),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionsListIsEmpty_ReturnsFailure()
    {
        var role = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionsToRoleCommand(role.Id, []),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenDuplicatePermissionNamesProvided_ReturnsConflict()
    {
        var role = await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionsToRoleCommand(role.Id, [UserPermissions.UsersView, UserPermissions.UsersView]),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenAnyPermissionMissingOrAlreadyAssigned_ReturnsFailureWithoutPersistingPartialChanges()
    {
        var role = await SeedRoleAsync(permissions: UserPermissions.UsersView);

        var result = await CreateHandler().Handle(
            new AddPermissionsToRoleCommand(role.Id, [UserPermissions.UsersCreate, UserPermissions.UsersView, "unknown.permission"]),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.HasCount(2, result.Errors);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .SingleAsync(r => r.Id == role.Id);

        Assert.HasCount(1, saved.Permissions);
        Assert.AreEqual(UserPermissions.UsersView, saved.Permissions.Single());
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var role = await SeedRoleAsync();

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                new AddPermissionsToRoleCommand(role.Id, [UserPermissions.UsersView]),
                cts.Token));
    }
}
