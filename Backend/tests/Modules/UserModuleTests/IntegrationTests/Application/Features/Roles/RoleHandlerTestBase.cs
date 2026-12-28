using Ardalis.Result;
using Microsoft.EntityFrameworkCore.Storage;
using UserModuleTests.IntegrationTests.Fixtures;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using UserModule.Infrastructure.UnitOfWork;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles;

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

    protected ICommitChanges CreateCommitChanges()
        => new CommitChanges(Context);

    protected static string UniqueTitle(string prefix = "Role")
        => $"{prefix}_{Guid.NewGuid():N}"[..24];

    protected async Task<Role> SeedRoleAsync(
        string? title = null,
        string description = "Integration test role",
        bool isActive = false,
        bool isDefault = false,
        params string[] permissions)
    {
        var role = new Role(title ?? UniqueTitle(), description, isDefault);

        if (isActive)
            role.Activate();

        foreach (var permission in permissions)
            role.AddPermission(permission);

        await Context.roles.AddAsync(role);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        return role;
    }
}
