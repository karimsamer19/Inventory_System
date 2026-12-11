using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Roles.Commands;

[TestClass]
public class AddPermissionsToRoleHandlerTests : RoleHandlerTestBase
{
    private AddPermissionsToRoleHandler CreateHandler()
        => new(CreateRoleRepository(), CreatePermissionRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenAllPermissionsAreValid_AssignsAllPermissionsAndPersists()
    {
        var role = await SeedRoleAsync();
        var first = await SeedPermissionAsync();
        var second = await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionsToRoleCommand(role.Id, [first.Id, second.Id]),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .Include(r => r.RolePermissions)
            .SingleAsync(r => r.Id == role.Id);

        Assert.HasCount(2, saved.RolePermissions);
        CollectionAssert.AreEquivalent(
            new[] { first.Id, second.Id },
            saved.RolePermissions.Select(rp => rp.PermissionId).ToArray());
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var permission = await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionsToRoleCommand(Guid.NewGuid(), [permission.Id]),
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
    public async Task Handle_WhenDuplicatePermissionIdsProvided_ReturnsConflict()
    {
        var role = await SeedRoleAsync();
        var permission = await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new AddPermissionsToRoleCommand(role.Id, [permission.Id, permission.Id]),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenAnyPermissionMissingOrAlreadyAssigned_ReturnsFailureWithoutPersistingPartialChanges()
    {
        var existing = await SeedPermissionAsync();
        var validNew = await SeedPermissionAsync();
        var missingId = Guid.NewGuid();
        var role = await SeedRoleAsync(permissionIds: existing.Id);

        var result = await CreateHandler().Handle(
            new AddPermissionsToRoleCommand(role.Id, [validNew.Id, existing.Id, missingId]),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.HasCount(2, result.Errors);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .Include(r => r.RolePermissions)
            .SingleAsync(r => r.Id == role.Id);

        Assert.HasCount(1, saved.RolePermissions);
        Assert.AreEqual(existing.Id, saved.RolePermissions.Single().PermissionId);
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
                new AddPermissionsToRoleCommand(role.Id, [permission.Id]),
                cts.Token));
    }
}
