using Microsoft.EntityFrameworkCore.Storage;
using Tests.Modules.UserModule.IntegrationTests.Fixtures;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.UnitOfWork;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using UserModule.Infrastructure.UnitOfWork;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Roles;

public abstract class RoleHandlerTestBase
{
    protected UserDbContext Context { get; private set; } = null!;
    private IDbContextTransaction _transaction = null!;

    [TestInitialize]
    public async Task TestInitialize()
    {
        Context = new UserDbContext(AssemblyFixture.Options);
        _transaction = await Context.Database.BeginTransactionAsync();
    }

    [TestCleanup]
    public async Task TestCleanup()
    {
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        await Context.DisposeAsync();
    }

    protected IRoleRepository CreateRoleRepository()
        => new RoleRepository(Context);

    protected IRoleCommandRepository CreateRoleCommandRepository()
        => new RoleCommandRepository(Context);

    protected IPermissionRepository CreatePermissionRepository()
        => new PermissionRepository(Context);

    protected ICommitChanges CreateCommitChanges()
        => new CommitChanges(Context);

    protected static string UniqueTitle(string prefix = "Role")
        => $"{prefix}_{Guid.NewGuid():N}"[..24];

    protected async Task<Permission> SeedPermissionAsync(string? title = null)
    {
        var permission = new Permission(
            title ?? UniqueTitle("Perm"),
            "Integration test permission");

        await Context.Permissions.AddAsync(permission);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        return permission;
    }

    protected async Task<Role> SeedRoleAsync(
        string? title = null,
        string description = "Integration test role",
        bool isActive = false,
        bool isDefault = false,
        params Guid[] permissionIds)
    {
        var role = new Role(title ?? UniqueTitle(), description, isDefault);

        if (isActive)
            role.Activate();

        foreach (var permissionId in permissionIds)
            role.AddPermission(permissionId);

        await Context.roles.AddAsync(role);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        return role;
    }
}
