using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModuleTests.UnitTests.Features.Roles;

internal sealed class FakeRoleRepository : IRoleRepository
{
    public Role? RoleById { get; set; }
    public Role? RoleByTitle { get; set; }
    public ICollection<Role> Roles { get; set; } = new List<Role>();
    public bool TitleExists { get; set; }
    public Guid? RequestedId { get; private set; }
    public string? RequestedTitle { get; private set; }
    public CancellationToken LastCancellationToken { get; private set; }

    public Task<Role?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        RequestedId = id;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(RoleById);
    }

    public Task<Role?> GetByTitleAsync(string title)
    {
        RequestedTitle = title;
        return Task.FromResult(RoleByTitle);
    }

    public Task<ICollection<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        LastCancellationToken = cancellationToken;
        return Task.FromResult(Roles);
    }

    public Task<bool> ExistsByTitleAsync(string title)
    {
        RequestedTitle = title;
        return Task.FromResult(TitleExists);
    }

    public Task<Role?> FindDefaultRole(CancellationToken cancellationToken = default)
    {
        LastCancellationToken = cancellationToken;
        return Task.FromResult(Roles.FirstOrDefault(role => role.IsDefault));
    }
}

internal sealed class FakeRoleCommandRepository : IRoleCommandRepository
{
    public Role? AddedRole { get; private set; }
    public Role? RemovedRole { get; private set; }

    public void Add(Role role) => AddedRole = role;

    public void Remove(Role role) => RemovedRole = role;
}

internal sealed class FakeCommitChanges : ICommitChanges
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

internal static class RoleFeatureTestData
{
    public static Role CreateRole(string title = "Test Role", string description = "Role description")
        => new(title, description);
}
