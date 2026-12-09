using Tests.Modules.UserModule.UnitTests.Features.Roles;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.ChangeUserStatus;
using UserModule.Domain.Enums;

namespace Tests.Modules.UserModule.UnitTests.Features.Users.Commands;

[TestClass]
public class ChangeUserStatusHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenUserExistsAndStatusChanges_UpdatesStatusAndCommits()
    {
        var user = UserFeatureTestData.CreateUser();
        var userRepository = new FakeUserRepository { UserById = user };
        var commitChanges = new FakeCommitChanges();
        var handler = new ChangeUserStatusHandler(userRepository, commitChanges);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(
            user.Id,
            new ChangeUserStatusCommand(new ChangeUserStatusDto(UserStatus.Active)),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreEqual(UserStatus.Active, user.Status);
        Assert.AreEqual(user.Id, userRepository.RequestedId);
        Assert.AreEqual(cts.Token, userRepository.LastCancellationToken);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFoundWithoutSaving()
    {
        var userRepository = new FakeUserRepository();
        var commitChanges = new FakeCommitChanges();
        var handler = new ChangeUserStatusHandler(userRepository, commitChanges);

        var result = await handler.Handle(
            "missing-user",
            new ChangeUserStatusCommand(new ChangeUserStatusDto(UserStatus.Active)),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenStatusIsUndefined_ReturnsFailureWithoutSaving()
    {
        var user = UserFeatureTestData.CreateUser();
        var userRepository = new FakeUserRepository { UserById = user };
        var commitChanges = new FakeCommitChanges();
        var handler = new ChangeUserStatusHandler(userRepository, commitChanges);

        var result = await handler.Handle(
            user.Id,
            new ChangeUserStatusCommand(new ChangeUserStatusDto((UserStatus)int.MaxValue)),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.AreEqual(UserStatus.Suspended, user.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenStatusIsUnchanged_ReturnsSuccessWithoutSaving()
    {
        var user = UserFeatureTestData.CreateUser();
        var userRepository = new FakeUserRepository { UserById = user };
        var commitChanges = new FakeCommitChanges();
        var handler = new ChangeUserStatusHandler(userRepository, commitChanges);

        var result = await handler.Handle(
            user.Id,
            new ChangeUserStatusCommand(new ChangeUserStatusDto(UserStatus.Suspended)),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
