using Microsoft.EntityFrameworkCore;
using Ardalis.Result;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.ChangeUserRole;

namespace UserModuleTests.IntegrationTests.Application.Features.Users.Commands;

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
            new ChangeUserRoleCommand(user.Id, new ChangeUserRoleDto(newRole.Id)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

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
            new ChangeUserRoleCommand("missing-user-id", new ChangeUserRoleDto(role.Id)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenUserIsNotActive_ReturnsFailureWithoutChangingRole()
    {
        var initialRole = await SeedRoleAsync(isActive: true);
        var newRole = await SeedRoleAsync(isActive: true);
        var user = await SeedUserAsync(isActive: false, roleId: initialRole.Id);

        var result = await CreateHandler().Handle(
            new ChangeUserRoleCommand(user.Id, new ChangeUserRoleDto(newRole.Id)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Conflict, result.Status);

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
            new ChangeUserRoleCommand(user.Id, new ChangeUserRoleDto(Guid.NewGuid())),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);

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
            new ChangeUserRoleCommand(user.Id, new ChangeUserRoleDto(inactiveRole.Id)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Conflict, result.Status);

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
            new ChangeUserRoleCommand(user.Id, new ChangeUserRoleDto(role.Id)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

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
            async () => await CreateHandler().Handle(
                new ChangeUserRoleCommand(user.Id, new ChangeUserRoleDto(newRole.Id)),
                cts.Token));
    }
}
