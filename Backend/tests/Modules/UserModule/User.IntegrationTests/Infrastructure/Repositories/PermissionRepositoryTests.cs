using Microsoft.EntityFrameworkCore;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using Tests.Modules.UserModule.IntegrationTests.Fixtures;

namespace Tests.Modules.UserModule.IntegrationTests.Infrastructure.Repositories;

[TestClass]
public class PermissionRepositoryTests
{
    // Each Arrange / Act / Assert step uses its own context, so we know the data
    // really reached PostgreSQL and was not just served from the change tracker.
    private static UserDbContext NewContext() => new(AssemblyFixture.Options);

    // The database is shared and NOT rolled back, so every test uses unique titles
    // and never assumes the tables are empty.
    private static string UniqueTitle(string prefix = "Permission") => $"{prefix}_{Guid.NewGuid():N}";

    private static async Task<Permission> SeedPermissionAsync(string? title = null)
    {
        await using var context = NewContext();

        var permission = new Permission(title ?? UniqueTitle(), "Integration test permission");
        context.Permissions.Add(permission);
        await context.SaveChangesAsync();
        return permission;
    }

    // The permission must already exist in the DB (FK from RolePermission).
    private static async Task AssignPermissionToNewRoleAsync(Guid permissionId)
    {
        await using var context = NewContext();

        var role = new Role(UniqueTitle("Role"), "Integration test role");
        role.AddPermission(permissionId);

        context.roles.Add(role);
        await context.SaveChangesAsync();
    }

    // ------------------------------------------------------------------
    // GetAllAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task GetAllAsync_ReturnsAllSeededPermissions()
    {
        var first = await SeedPermissionAsync();
        var second = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetAllAsync();

        var ids = result.Select(p => p.Id).ToList();
        Assert.Contains(first.Id, ids);
        Assert.Contains(second.Id, ids);
    }

    [TestMethod]
    public async Task GetAllAsync_IncludesRolesPermission_WhenPermissionIsAssigned()
    {
        var permission = await SeedPermissionAsync();
        await AssignPermissionToNewRoleAsync(permission.Id);

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetAllAsync();

        var loaded = result.Single(p => p.Id == permission.Id);
        Assert.HasCount(1, loaded.RolesPermission);
    }

    // ------------------------------------------------------------------
    // GetAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task GetAsync_WhenPermissionExists_ReturnsPermission()
    {
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetAsync(seeded.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(seeded.Id, result.Id);
        Assert.AreEqual(seeded.Title, result.Title);
        Assert.AreEqual(seeded.Description, result.Description);
    }

    [TestMethod]
    public async Task GetAsync_WhenMultiplePermissionsExist_ReturnsOnlyMatching()
    {
        await SeedPermissionAsync();
        var target = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetAsync(target.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(target.Id, result.Id);
        Assert.AreEqual(target.Title, result.Title);
    }

    [TestMethod]
    public async Task GetAsync_WhenPermissionDoesNotExist_ReturnsNull()
    {
        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetAsync(Guid.NewGuid());

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetAsync_WhenIdIsEmpty_ReturnsNull()
    {
        await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetAsync(Guid.Empty);

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetAsync_WhenPermissionIsNotAssigned_ReturnsEmptyRolesPermission()
    {
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetAsync(seeded.Id);

        Assert.IsNotNull(result);
        Assert.IsEmpty(result.RolesPermission);
        Assert.IsFalse(result.IsAssigned());
    }

    [TestMethod]
    public async Task GetAsync_WhenPermissionIsAssigned_IncludesRolesPermission()
    {
        var seeded = await SeedPermissionAsync();
        await AssignPermissionToNewRoleAsync(seeded.Id);

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetAsync(seeded.Id);

        Assert.IsNotNull(result);
        Assert.HasCount(1, result.RolesPermission);
        Assert.IsTrue(result.IsAssigned());
    }

    [TestMethod]
    public async Task GetAsync_WhenAssignedToMultipleRoles_IncludesAllRolesPermission()
    {
        var seeded = await SeedPermissionAsync();
        await AssignPermissionToNewRoleAsync(seeded.Id);
        await AssignPermissionToNewRoleAsync(seeded.Id);

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetAsync(seeded.Id);

        Assert.IsNotNull(result);
        Assert.HasCount(2, result.RolesPermission);
    }

    // ------------------------------------------------------------------
    // GetByTitleAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task GetByTitleAsync_WhenTitleExists_ReturnsPermission()
    {
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetByTitleAsync(seeded.Title);

        Assert.IsNotNull(result);
        Assert.AreEqual(seeded.Id, result.Id);
    }

    [TestMethod]
    public async Task GetByTitleAsync_WhenMultiplePermissionsExist_ReturnsCorrectOne()
    {
        await SeedPermissionAsync();
        var target = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetByTitleAsync(target.Title);

        Assert.IsNotNull(result);
        Assert.AreEqual(target.Id, result.Id);
    }

    [TestMethod]
    public async Task GetByTitleAsync_WhenTitleDoesNotExist_ReturnsNull()
    {
        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetByTitleAsync(UniqueTitle("Missing"));

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetByTitleAsync_IsCaseSensitive()
    {
        // Documents the CURRENT behavior: Title is compared with ==,
        // which PostgreSQL treats as case-sensitive.
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetByTitleAsync(seeded.Title.ToUpperInvariant());

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetByTitleAsync_WhenPermissionIsAssigned_IncludesRolesPermission()
    {
        var seeded = await SeedPermissionAsync();
        await AssignPermissionToNewRoleAsync(seeded.Id);

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.GetByTitleAsync(seeded.Title);

        Assert.IsNotNull(result);
        Assert.HasCount(1, result.RolesPermission);
    }

    // ------------------------------------------------------------------
    // ExistsByTitleAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task ExistsByTitleAsync_WhenTitleExists_ReturnsTrue()
    {
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.ExistsByTitleAsync(seeded.Title);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task ExistsByTitleAsync_WhenTitleDoesNotExist_ReturnsFalse()
    {
        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.ExistsByTitleAsync(UniqueTitle("Missing"));

        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task ExistsByTitleAsync_IsCaseSensitive()
    {
        // Documents the CURRENT behavior (same reason as GetByTitleAsync).
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionRepository(context);

        var result = await repo.ExistsByTitleAsync(seeded.Title.ToUpperInvariant());

        Assert.IsFalse(result);
    }
}