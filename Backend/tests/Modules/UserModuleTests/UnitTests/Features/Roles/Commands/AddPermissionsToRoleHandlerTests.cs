using BuildingBlocks.Application.Authorization;
using UserModule.Application.Authorization;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;

namespace UserModuleTests.UnitTests.Features.Roles.Commands;

[TestClass]
public class AddPermissionsToRoleHandlerTests
{
    private static IPermissionProvider[] CreateProviders() => [new UserPermissionProvider()];

    [TestMethod]
    public async Task Handle_WhenRoleAndPermissionsExist_AddsPermissionsAndCommits()
    {
        var role = RoleFeatureTestData.CreateRole();
        var permissions = new List<string>
        {
            UserPermissions.UsersView,
            UserPermissions.UsersCreate
        };

        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            CreateProviders(),
            commitChanges);

        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(role.Id, permissions),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.HasCount(2, role.Permissions);

        foreach (var permission in permissions)
        {
            Assert.Contains(permission, role.Permissions);
        }

        Assert.AreEqual(role.Id, roleRepository.RequestedId);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFoundWithoutCheckingPermissionsOrSaving()
    {
        var roleRepository = new FakeRoleRepository();
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            CreateProviders(),
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                Guid.NewGuid(),
                new List<string> { UserPermissions.UsersView }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionsListIsEmpty_ReturnsFailureWithoutCheckingPermissionsOrSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            CreateProviders(),
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<string>()),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionNamesContainDuplicates_ReturnsConflictWithoutCheckingPermissionsOrSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            CreateProviders(),
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<string> { UserPermissions.UsersView, UserPermissions.UsersView }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsFailureWithoutAddingOrSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            CreateProviders(),
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<string> { "unknown.permission" }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsEmpty(role.Permissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionAlreadyAssigned_ReturnsFailureWithoutAddingOrSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        role.AddPermission(UserPermissions.UsersView);

        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            CreateProviders(),
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<string> { UserPermissions.UsersView }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.HasCount(1, role.Permissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenMultiplePermissionsHaveErrors_ReturnsFailureWithAllErrorsWithoutSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        role.AddPermission(UserPermissions.UsersView);

        var roleRepository = new FakeRoleRepository { RoleById = role };
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            CreateProviders(),
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<string>
                {
                    UserPermissions.UsersView,
                    "unknown.permission"
                }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.HasCount(2, result.Errors);
        Assert.HasCount(1, role.Permissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}
