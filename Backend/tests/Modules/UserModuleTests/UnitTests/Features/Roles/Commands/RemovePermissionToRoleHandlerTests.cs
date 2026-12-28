using UserModule.Application.Authorization;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.RemovePermissionToRole;

namespace UserModuleTests.UnitTests.Features.Roles.Commands;

[TestClass]
public class RemovePermissionToRoleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenRoleAndPermissionAreAssigned_RemovesPermissionAndCommits()
    {
        var role = RoleFeatureTestData.CreateRole();
        role.AddPermission(UserPermissions.UsersView);
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();
        var handler = new RemovePermissionToRoleHandler(roleRepository, commitChanges);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(
            new RemovePermissionToRoleCommand(new RemovePermissionToRoleDto(role.Id, UserPermissions.UsersView)),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.IsEmpty(role.Permissions);
        Assert.AreEqual(role.Id, roleRepository.RequestedId);
        Assert.AreEqual(cts.Token, roleRepository.LastCancellationToken);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFoundWithoutSaving()
    {
        var roleRepository = new FakeRoleRepository();
        var commitChanges = new FakeCommitChanges();
        var handler = new RemovePermissionToRoleHandler(roleRepository, commitChanges);

        var result = await handler.Handle(
            new RemovePermissionToRoleCommand(new RemovePermissionToRoleDto(Guid.NewGuid(), UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionIsNotAssigned_ReturnsConflictWithoutSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();
        var handler = new RemovePermissionToRoleHandler(roleRepository, commitChanges);

        var result = await handler.Handle(
            new RemovePermissionToRoleCommand(new RemovePermissionToRoleDto(role.Id, UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
        Assert.IsEmpty(role.Permissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
