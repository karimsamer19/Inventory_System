using BuildingBlocks.Application.Authorization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UserModule.Application.Authorization;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.AddPermissionToRole;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;
using UserModule.Domain.Entities;

namespace UserModuleTests.UnitTests.Authorization;

[TestClass]
public class PermissionSystemTests
{
    [TestMethod]
    public async Task AddPermissionToRole_UnknownPermissionName_IsRejected()
    {
        var role = new Role("Manager", "Manager role description");
        role.Activate();

        var roleRepo = new FakeRoleRepository(role);
        var providers = new IPermissionProvider[] { new UserPermissionProvider() };
        var uow = new FakeCommitChanges();
        var handler = new AddPermissionToRoleHandler(roleRepo, providers, uow);

        var result = await handler.Handle(
            new AddPermissionToRoleCommand(new AddPermissionToRoleDto(role.Id, "nonexistent.action")),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsEmpty(role.Permissions);
    }

    [TestMethod]
    public void Role_AddPermission_Duplicate_IsRejected()
    {
        var role = new Role("Admin", "Admin role description");
        role.AddPermission(UserPermissions.UsersView);

        Assert.Throws<Exception>(() => role.AddPermission(UserPermissions.UsersView));
    }

    [TestMethod]
    public void Role_RemovePermission_Missing_IsRejected()
    {
        var role = new Role("Admin", "Admin role description");

        Assert.Throws<Exception>(() => role.RemovePermission(UserPermissions.UsersDelete));
    }

    [TestMethod]
    public void ActiveRole_WithPermission_GrantsAccess()
    {
        var role = new Role("Admin", "Admin role description");
        role.Activate();
        role.AddPermission(UserPermissions.UsersView);

        Assert.IsTrue(role.IsActive);
        Assert.IsTrue(role.Permissions.Contains(UserPermissions.UsersView));
    }

    [TestMethod]
    public void InactiveRole_WithPermission_GrantsNothing()
    {
        var role = new Role("Admin", "Admin role description");
        role.AddPermission(UserPermissions.UsersView);

        Assert.IsFalse(role.IsActive);
    }

    private sealed class FakeRoleRepository(Role role) : IRoleRepository
    {
        public Task<ICollection<Role>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<ICollection<Role>>(new[] { role });

        public Task<Role?> GetAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult<Role?>(role.Id == id ? role : null);

        public Task<Role?> GetByTitleAsync(string title)
            => Task.FromResult<Role?>(role.Title == title ? role : null);

        public Task<bool> ExistsByTitleAsync(string title)
            => Task.FromResult(role.Title == title);

        public Task<Role?> FindDefaultRole(CancellationToken cancellationToken = default)
            => Task.FromResult<Role?>(role.IsDefault ? role : null);
    }

    private sealed class FakeCommitChanges : ICommitChanges
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(1);
    }
}
