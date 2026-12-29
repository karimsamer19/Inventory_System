using Microsoft.EntityFrameworkCore;
using Ardalis.Result;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.ChangeUserStatus;
using UserModule.Domain.Enums;

namespace UserModuleTests.IntegrationTests.Application.Features.Users.Commands;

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
            new ChangeUserStatusCommand(user.Id, new ChangeUserStatusDto(targetStatus)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(targetStatus, saved.Status);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            new ChangeUserStatusCommand("missing-user-id", new ChangeUserStatusDto(UserStatus.Active)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenStatusIsUndefined_ReturnsFailureWithoutUpdatingDatabase()
    {
        var user = await SeedUserAsync(isActive: false);

        var result = await CreateHandler().Handle(
            new ChangeUserStatusCommand(user.Id, new ChangeUserStatusDto((UserStatus)999)),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Invalid, result.Status);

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
            new ChangeUserStatusCommand(user.Id, new ChangeUserStatusDto(UserStatus.Active)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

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
            async () => await CreateHandler().Handle(
                new ChangeUserStatusCommand(user.Id, new ChangeUserStatusDto(UserStatus.Active)),
                cts.Token));
    }
}
