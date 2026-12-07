using Microsoft.EntityFrameworkCore;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using Tests.Modules.UserModule.IntegrationTests.Fixtures;

namespace Tests.Modules.UserModule.IntegrationTests.Infrastructure.Repositories;

[TestClass]
public class PermissionCommandRepositoryTests
{
    private static UserDbContext NewContext() => new(AssemblyFixture.Options);

    private static string UniqueTitle(string prefix = "Permission") =>
        $"{prefix}_{Guid.NewGuid():N}";

    private static Permission BuildPermission() =>
        new(UniqueTitle(), "Integration test permission");

    private static async Task<Permission> SeedPermissionAsync()
    {
        await using var context = NewContext();

        var permission = BuildPermission();

        context.Permissions.Add(permission);
        await context.SaveChangesAsync();

        return permission;
    }

    private static async Task<Permission?> LoadPermissionAsync(Guid id)
    {
        await using var context = NewContext();

        return await context.Permissions
            .Include(p => p.RolesPermission)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    // ---------------- Add ----------------

    [TestMethod]
    public async Task Add_ThenSaveChanges_PersistsPermission()
    {
        var permission = BuildPermission();

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);

            repo.Add(permission);
            await context.SaveChangesAsync();
        }

        var saved = await LoadPermissionAsync(permission.Id);

        Assert.IsNotNull(saved);
        Assert.AreEqual(permission.Title, saved.Title);
        Assert.AreEqual(permission.Description, saved.Description);
        Assert.IsEmpty(saved.RolesPermission);
    }

    [TestMethod]
    public async Task Add_WithoutSaveChanges_DoesNotPersistPermission()
    {
        var permission = BuildPermission();

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);

            repo.Add(permission);
        }

        Assert.IsNull(await LoadPermissionAsync(permission.Id));
    }

    [TestMethod]
    public async Task Add_WhenPermissionAlreadyExists_SaveChangesThrowsDbUpdateException()
    {
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        repo.Add(seeded);

        await Assert.ThrowsExactlyAsync<DbUpdateException>(
            () => context.SaveChangesAsync());
    }

    [TestMethod]
    public void Add_WhenPermissionIsNull_ThrowsArgumentNullException()
    {
        using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        Assert.ThrowsExactly<ArgumentNullException>(() => repo.Add(null!));
    }

    // ---------------- Remove ----------------

    [TestMethod]
    public async Task Remove_ThenSaveChanges_DeletesOnlyTargetPermission()
    {
        var target = await SeedPermissionAsync();
        var other = await SeedPermissionAsync();

        await using (var context = NewContext())
        {
            var permission = await context.Permissions.FindAsync([target.Id]);
            Assert.IsNotNull(permission);

            var repo = new PermissionCommandRepository(context);

            repo.Remove(permission);
            await context.SaveChangesAsync();
        }

        Assert.IsNull(await LoadPermissionAsync(target.Id));
        Assert.IsNotNull(await LoadPermissionAsync(other.Id));
    }

    [TestMethod]
    public async Task Remove_WithoutSaveChanges_DoesNotDeletePermission()
    {
        var seeded = await SeedPermissionAsync();

        await using (var context = NewContext())
        {
            var permission = await context.Permissions.FindAsync([seeded.Id]);
            Assert.IsNotNull(permission);

            var repo = new PermissionCommandRepository(context);

            repo.Remove(permission);
        }

        Assert.IsNotNull(await LoadPermissionAsync(seeded.Id));
    }

    [TestMethod]
    public void Remove_WhenPermissionIsNull_ThrowsArgumentNullException()
    {
        using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        Assert.ThrowsExactly<ArgumentNullException>(() => repo.Remove(null!));
    }
}