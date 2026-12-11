using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.ChangeUserStatus;
using UserModule.Domain.Enums;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Users.Commands;

[TestClass]
public class ChangeUserStatusHandlerTests : UserHandlerTestBase
{
    private ChangeUserStatusHandler CreateHandler()
        => new(CreateUserRepository(), CreateCommitChanges());

    [TestMethod]
    [DataRow(UserStatus.Active)]
    [DataRow(UserStatus.InActive)]
    public async Task Handle_WhenUserExistsAndStatusChanges_UpdatesAndPersistsStatus(UserStatus targetStatus)
    {
        var user = await SeedUserAsync(isActive: false);

        var result = await CreateHandler().Handle(
            user.Id,
            new ChangeUserStatusCommand(new ChangeUserStatusDto(targetStatus)));

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(targetStatus, saved.Status);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            "missing-user-id",
            new ChangeUserStatusCommand(new ChangeUserStatusDto(UserStatus.Active)));

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenStatusIsUndefined_ReturnsFailureWithoutUpdatingDatabase()
    {
        var user = await SeedUserAsync(isActive: false);

        var result = await CreateHandler().Handle(
            user.Id,
            new ChangeUserStatusCommand(new ChangeUserStatusDto((UserStatus)999)));

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(UserStatus.Suspended, saved.Status);
    }

    [TestMethod]
    public async Task Handle_WhenStatusIsAlreadySame_ReturnsSuccess()
    {
        var user = await SeedUserAsync(isActive: true);

        var result = await CreateHandler().Handle(
            user.Id,
            new ChangeUserStatusCommand(new ChangeUserStatusDto(UserStatus.Active)));

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(UserStatus.Active, saved.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var user = await SeedUserAsync(isActive: false);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                user.Id,
                new ChangeUserStatusCommand(new ChangeUserStatusDto(UserStatus.Active)),
                cts.Token));
    }
}
