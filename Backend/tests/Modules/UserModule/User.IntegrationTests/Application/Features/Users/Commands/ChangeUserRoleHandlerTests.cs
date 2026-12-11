using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.ChangeUserRole;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Users.Commands;

[TestClass]
public class ChangeUserRoleHandlerTests : UserHandlerTestBase
{
    private ChangeUserRoleHandler CreateHandler()
        => new(CreateUserRepository(), CreateRoleRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenActiveUserAndActiveRoleExist_UpdatesAndPersistsRole()
    {
        var initialRole = await SeedRoleAsync(isActive: true);
        var newRole = await SeedRoleAsync(isActive: true);
        var user = await SeedUserAsync(isActive: true, roleId: initialRole.Id);

        var result = await CreateHandler().Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(newRole.Id)));

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(newRole.Id, saved.RoleId);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var role = await SeedRoleAsync(isActive: true);

        var result = await CreateHandler().Handle(
            "missing-user-id",
            new ChangeUserRoleCommand(new ChangeUserRoleDto(role.Id)));

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenUserIsNotActive_ReturnsFailureWithoutChangingRole()
    {
        var initialRole = await SeedRoleAsync(isActive: true);
        var newRole = await SeedRoleAsync(isActive: true);
        var user = await SeedUserAsync(isActive: false, roleId: initialRole.Id);

        var result = await CreateHandler().Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(newRole.Id)));

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(initialRole.Id, saved.RoleId);
    }

    [TestMethod]
    public async Task Handle_WhenTargetRoleDoesNotExist_ReturnsNotFoundWithoutChangingRole()
    {
        var initialRole = await SeedRoleAsync(isActive: true);
        var user = await SeedUserAsync(isActive: true, roleId: initialRole.Id);

        var result = await CreateHandler().Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(Guid.NewGuid())));

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(initialRole.Id, saved.RoleId);
    }

    [TestMethod]
    public async Task Handle_WhenTargetRoleIsNotActive_ReturnsFailureWithoutChangingRole()
    {
        var initialRole = await SeedRoleAsync(isActive: true);
        var inactiveRole = await SeedRoleAsync(isActive: false);
        var user = await SeedUserAsync(isActive: true, roleId: initialRole.Id);

        var result = await CreateHandler().Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(inactiveRole.Id)));

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(initialRole.Id, saved.RoleId);
    }

    [TestMethod]
    public async Task Handle_WhenUserAlreadyHasRole_ReturnsSuccess()
    {
        var role = await SeedRoleAsync(isActive: true);
        var user = await SeedUserAsync(isActive: true, roleId: role.Id);

        var result = await CreateHandler().Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(role.Id)));

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(role.Id, saved.RoleId);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var initialRole = await SeedRoleAsync(isActive: true);
        var newRole = await SeedRoleAsync(isActive: true);
        var user = await SeedUserAsync(isActive: true, roleId: initialRole.Id);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                user.Id,
                new ChangeUserRoleCommand(new ChangeUserRoleDto(newRole.Id)),
                cts.Token));
    }
}
