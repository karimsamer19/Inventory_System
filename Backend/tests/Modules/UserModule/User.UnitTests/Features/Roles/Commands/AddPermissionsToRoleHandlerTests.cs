using Moq;
using Tests.Modules.UserModule.UnitTests.Features.Roles;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Commands;

[TestClass]
public class AddPermissionsToRoleHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenRoleAndPermissionsExist_AddsPermissionsAndCommits()
    {
        var role = RoleFeatureTestData.CreateRole();
        var permissionIds = new List<Guid>
        {
            Guid.NewGuid(),
            Guid.NewGuid()
        };

        var roleRepository = new FakeRoleRepository { RoleById = role };

        var permissionRepository = new Mock<IPermissionRepository>();

        foreach (var permissionId in permissionIds)
        {
            permissionRepository
                .Setup(x => x.ExistsByIdAsync(
                    permissionId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
        }

        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            permissionRepository.Object,
            commitChanges);

        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(role.Id, permissionIds),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.HasCount(2, role.RolePermissions);

        foreach (var permissionId in permissionIds)
        {
            Assert.IsTrue(
                role.RolePermissions.Any(rp => rp.PermissionId == permissionId));
        }

        Assert.AreEqual(role.Id, roleRepository.RequestedId);
        Assert.HasCount(2, permissionRepository.Invocations);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFoundWithoutCheckingPermissionsOrSaving()
    {
        var roleRepository = new FakeRoleRepository();
        var permissionRepository = new Mock<IPermissionRepository>();
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            permissionRepository.Object,
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                Guid.NewGuid(),
                new List<Guid> { Guid.NewGuid() }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsEmpty(permissionRepository.Invocations);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionsListIsEmpty_ReturnsFailureWithoutCheckingPermissionsOrSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionRepository = new Mock<IPermissionRepository>();
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            permissionRepository.Object,
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<Guid>()),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsEmpty(permissionRepository.Invocations);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionIdsContainDuplicates_ReturnsConflictWithoutCheckingPermissionsOrSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var permissionId = Guid.NewGuid();

        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionRepository = new Mock<IPermissionRepository>();
        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            permissionRepository.Object,
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<Guid> { permissionId, permissionId }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Conflict, result.Status);
        Assert.IsEmpty(permissionRepository.Invocations);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsFailureWithoutAddingOrSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var permissionId = Guid.NewGuid();

        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionRepository = new Mock<IPermissionRepository>();

        permissionRepository
            .Setup(x => x.ExistsByIdAsync(
                permissionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            permissionRepository.Object,
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<Guid> { permissionId }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsEmpty(role.RolePermissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionAlreadyAssigned_ReturnsFailureWithoutAddingOrSaving()
    {
        var role = RoleFeatureTestData.CreateRole();
        var permissionId = Guid.NewGuid();

        role.AddPermission(permissionId);

        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionRepository = new Mock<IPermissionRepository>();

        permissionRepository
            .Setup(x => x.ExistsByIdAsync(
                permissionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            permissionRepository.Object,
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<Guid> { permissionId }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.HasCount(1, role.RolePermissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_WhenMultiplePermissionsHaveErrors_ReturnsFailureWithAllErrorsWithoutSaving()
    {
        var role = RoleFeatureTestData.CreateRole();

        var existingPermissionId = Guid.NewGuid();
        var missingPermissionId = Guid.NewGuid();

        role.AddPermission(existingPermissionId);

        var roleRepository = new FakeRoleRepository { RoleById = role };
        var permissionRepository = new Mock<IPermissionRepository>();

        permissionRepository
            .Setup(x => x.ExistsByIdAsync(
                existingPermissionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        permissionRepository
            .Setup(x => x.ExistsByIdAsync(
                missingPermissionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var commitChanges = new FakeCommitChanges();

        var handler = new AddPermissionsToRoleHandler(
            roleRepository,
            permissionRepository.Object,
            commitChanges);

        var result = await handler.Handle(
            new AddPermissionsToRoleCommand(
                role.Id,
                new List<Guid>
                {
                    existingPermissionId,
                    missingPermissionId
                }),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.HasCount(2, result.Errors);
        Assert.HasCount(1, role.RolePermissions);
        Assert.AreEqual(0, commitChanges.CallCount);
    }
}