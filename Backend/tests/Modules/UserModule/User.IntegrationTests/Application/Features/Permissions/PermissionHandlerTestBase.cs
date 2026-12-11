using Microsoft.EntityFrameworkCore.Storage;
using Tests.Modules.UserModule.IntegrationTests.Fixtures;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.UnitOfWork;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using UserModule.Infrastructure.UnitOfWork;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Permissions;

public abstract class PermissionHandlerTestBase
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

    protected IPermissionRepository CreatePermissionRepository()
        => new PermissionRepository(Context);

    protected IPermissionCommandRepository CreatePermissionCommandRepository()
        => new PermissionCommandRepository(Context);

    protected ICommitChanges CreateCommitChanges()
        => new CommitChanges(Context);

    protected static string UniqueTitle(string prefix = "Perm")
        => $"{prefix}_{Guid.NewGuid():N}"[..24];

    protected async Task<Permission> SeedPermissionAsync(
        string? title = null,
        string description = "Integration test permission")
    {
        var permission = new Permission(title ?? UniqueTitle(), description);

        await Context.Permissions.AddAsync(permission);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        return permission;
    }
}
