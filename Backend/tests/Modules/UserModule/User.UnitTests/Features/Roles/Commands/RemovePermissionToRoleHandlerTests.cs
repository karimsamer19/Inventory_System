using Tests.Modules.UserModule.UnitTests.Features.Permissions;
using Tests.Modules.UserModule.UnitTests.Features.Roles;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.RemovePermissionToRole;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Commands;

[TestClass]
public class RemovePermissionToRoleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenRoleAndPermissionAreAssigned_RemovesPermissionAndCommits()
    {
        var role = RoleFeatureTestData.CreateRole();
        var permissionId = Guid.NewGuid();
        role.AddPermission(permissionId);
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionRepository = new FakePermissionRepository { PermissionExists = true };
        var commitChanges = new FakeCommitChanges();
        var handler = new RemovePermissionToRoleHandler(roleRepository, permissionRepository, commitChanges);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(
            new RemovePermissionToRoleCommand(new RemovePermissionToRoleDto(role.Id, permissionId)),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.IsEmpty(role.RolePermissions);
        Assert.AreEqual(role.Id, roleRepository.RequestedId);
        Assert.AreEqual(permissionId, permissionRepository.RequestedId);
        Assert.AreEqual(cts.Token, roleRepository.LastCancellationToken);
        Assert.AreEqual(cts.Token, permissionRepository.LastCancellationToken);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFoundWithoutSaving()
    {
        var roleRepository = new FakeRoleRepository();
        var permissionRepository = new FakePermissionRepository { PermissionExists = true };
        var commitChanges = new FakeCommitChanges();
        var handler = new RemovePermissionToRoleHandler(roleRepository, permissionRepository, commitChanges);

        var result = await handler.Handle(
            new RemovePermissionToRoleCommand(new RemovePermissionToRoleDto(Guid.NewGuid(), Guid.NewGuid())),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsNull(permissionRepository.RequestedId);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNotFoundWithoutSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionRepository = new FakePermissionRepository();
        var commitChanges = new FakeCommitChanges();
        var handler = new RemovePermissionToRoleHandler(roleRepository, permissionRepository, commitChanges);

        var result = await handler.Handle(
            new RemovePermissionToRoleCommand(new RemovePermissionToRoleDto(role.Id, Guid.NewGuid())),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsEmpty(role.RolePermissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionIsNotAssigned_ReturnsConflictWithoutSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionRepository = new FakePermissionRepository { PermissionExists = true };
        var commitChanges = new FakeCommitChanges();
        var handler = new RemovePermissionToRoleHandler(roleRepository, permissionRepository, commitChanges);

        var result = await handler.Handle(
            new RemovePermissionToRoleCommand(new RemovePermissionToRoleDto(role.Id, Guid.NewGuid())),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
        Assert.IsEmpty(role.RolePermissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
