using Tests.Modules.UserModule.UnitTests.Features.Roles;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.ChangeUserRole;

namespace Tests.Modules.UserModule.UnitTests.Features.Users.Commands;

[TestClass]
public class ChangeUserRoleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenActiveUserAndActiveRoleExist_ChangesRoleAndCommits()
    {
        var user = UserFeatureTestData.CreateUser();
        user.Activate();

        var role = RoleFeatureTestData.CreateRole("New Role");
        role.Activate();

        var userRepository = new FakeUserRepository { UserById = user };
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();

        var handler = new ChangeUserRoleHandler(
            userRepository,
            roleRepository,
            commitChanges);

        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(role.Id)),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreEqual(role.Id, user.RoleId);
        Assert.AreEqual(user.Id, userRepository.RequestedId);
        Assert.AreEqual(role.Id, roleRepository.RequestedId);
        Assert.AreEqual(cts.Token, userRepository.LastCancellationToken);
        Assert.AreEqual(cts.Token, roleRepository.LastCancellationToken);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFoundWithoutLookingUpRoleOrSaving()
    {
        var userRepository = new FakeUserRepository();
        var roleRepository = new FakeRoleRepository();
        var commitChanges = new FakeCommitChanges();

        var handler = new ChangeUserRoleHandler(
            userRepository,
            roleRepository,
            commitChanges);

        var result = await handler.Handle(
            "missing-user",
            new ChangeUserRoleCommand(new ChangeUserRoleDto(Guid.NewGuid())),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNull(roleRepository.RequestedId);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFoundWithoutSaving()
    {
        var user = UserFeatureTestData.CreateUser();
        user.Activate();

        var originalRoleId = user.RoleId;

        var userRepository = new FakeUserRepository { UserById = user };
        var roleRepository = new FakeRoleRepository();
        var commitChanges = new FakeCommitChanges();

        var handler = new ChangeUserRoleHandler(
            userRepository,
            roleRepository,
            commitChanges);

        var result = await handler.Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(Guid.NewGuid())),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(originalRoleId, user.RoleId);
        Assert.IsNotNull(roleRepository.RequestedId);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenUserIsInactive_ReturnsFailureWithoutLookingUpRoleOrSaving()
    {
        var user = UserFeatureTestData.CreateUser();

        var userRepository = new FakeUserRepository { UserById = user };
        var roleRepository = new FakeRoleRepository();
        var commitChanges = new FakeCommitChanges();

        var handler = new ChangeUserRoleHandler(
            userRepository,
            roleRepository,
            commitChanges);

        var result = await handler.Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(Guid.NewGuid())),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsNull(roleRepository.RequestedId);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenRoleIsInactive_ReturnsFailureWithoutSaving()
    {
        var user = UserFeatureTestData.CreateUser();
        user.Activate();

        var role = RoleFeatureTestData.CreateRole("Inactive Role");

        var userRepository = new FakeUserRepository { UserById = user };
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();

        var handler = new ChangeUserRoleHandler(
            userRepository,
            roleRepository,
            commitChanges);

        var result = await handler.Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(role.Id)),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.AreEqual(user.Id, userRepository.RequestedId);
        Assert.AreEqual(role.Id, roleRepository.RequestedId);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenUserAlreadyHasRole_ReturnsSuccessWithoutSaving()
    {
        var user = UserFeatureTestData.CreateUser();
        user.Activate();

        var role = RoleFeatureTestData.CreateRole();
        role.Activate();

        user.UpdateRole(role.Id);

        var userRepository = new FakeUserRepository { UserById = user };
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();

        var handler = new ChangeUserRoleHandler(
            userRepository,
            roleRepository,
            commitChanges);

        var result = await handler.Handle(
            user.Id,
            new ChangeUserRoleCommand(new ChangeUserRoleDto(role.Id)),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}