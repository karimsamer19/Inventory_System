using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModuleTests.UnitTests.Features.Permissions;

internal sealed class FakePermissionRepository : IPermissionRepository
{
    public Permission? PermissionById { get; set; }
    public Permission? PermissionByTitle { get; set; }
    public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    public bool TitleExists { get; set; }
    public bool PermissionExists { get; set; }
    public Guid? RequestedId { get; private set; }
    public string? RequestedTitle { get; private set; }
    public CancellationToken LastCancellationToken { get; private set; }

    public Task<Permission?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        RequestedId = id;
        return Task.FromResult(PermissionById);
    }

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        RequestedId = id;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(PermissionExists);
    }

    public Task<Permission?> GetByTitleAsync(string title, CancellationToken cancellationToken = default)
    {
        RequestedTitle = title;
        return Task.FromResult(PermissionByTitle);
    }

    public Task<ICollection<Permission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        LastCancellationToken = cancellationToken;
        return Task.FromResult(Permissions);
    }

    public Task<bool> ExistsByTitleAsync(string title)
    {
        RequestedTitle = title;
        return Task.FromResult(TitleExists);
    }
}

internal sealed class FakePermissionCommandRepository : IPermissionCommandRepository
{
    public Permission? AddedPermission { get; private set; }
    public Permission? RemovedPermission { get; private set; }

    public void Add(Permission permission) => AddedPermission = permission;

    public void Remove(Permission permission) => RemovedPermission = permission;
}

internal sealed class FakePermissionCommitChanges : ICommitChanges
{
    public int Result { get; set; } = 1;
    public int CallCount { get; private set; }
    public CancellationToken LastCancellationToken { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        CallCount++;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(Result);
    }
}

internal static class PermissionFeatureTestData
{
    public static Permission CreatePermission(
        string title = "Test Permission",
        string description = "Permission description")
        => new(title, description);
}
