using BuildingBlocks.Application.Authorization;
using UserModule.Application.Authorization;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.AddPermissionToRole;

namespace UserModuleTests.UnitTests.Features.Roles.Commands;

[TestClass]
public class AddPermissionToRoleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenRoleAndPermissionExist_AddsPermissionAndCommits()
    {
        var role = RoleFeatureTestData.CreateRole();
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionProviders = new IPermissionProvider[] { new UserPermissionProvider() };
        var commitChanges = new FakeCommitChanges();
        var handler = new AddPermissionToRoleHandler(roleRepository, permissionProviders, commitChanges);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, UserPermissions.UsersView)),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreEqual(UserPermissions.UsersView, role.Permissions.Single());
        Assert.AreEqual(role.Id, roleRepository.RequestedId);
        Assert.AreEqual(cts.Token, roleRepository.LastCancellationToken);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFoundWithoutSaving()
    {
        var roleRepository = new FakeRoleRepository();
        var permissionProviders = new IPermissionProvider[] { new UserPermissionProvider() };
        var commitChanges = new FakeCommitChanges();
        var handler = new AddPermissionToRoleHandler(roleRepository, permissionProviders, commitChanges);

        var result = await handler.Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(Guid.NewGuid(), UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsFailedWithoutSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionProviders = new IPermissionProvider[] { new UserPermissionProvider() };
        var commitChanges = new FakeCommitChanges();
        var handler = new AddPermissionToRoleHandler(roleRepository, permissionProviders, commitChanges);

        var result = await handler.Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, "unknown.action")),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsEmpty(role.Permissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionIsAlreadyAssigned_ReturnsConflictWithoutSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        role.AddPermission(UserPermissions.UsersView);
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionProviders = new IPermissionProvider[] { new UserPermissionProvider() };
        var commitChanges = new FakeCommitChanges();
        var handler = new AddPermissionToRoleHandler(roleRepository, permissionProviders, commitChanges);

        var result = await handler.Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, UserPermissions.UsersView)),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
        Assert.HasCount(1, role.Permissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
