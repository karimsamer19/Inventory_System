using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using UserModule.IntegrationTests.Fixtures;

namespace UserModule.IntegrationTests.Repositories;

[TestClass]
public class PermissionCommandRepositoryTests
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
        context.permissions.Add(permission);
        await context.SaveChangesAsync();
        return permission;
    }

    private static async Task<Permission?> LoadPermissionAsync(Guid id)
    {
        await using var context = NewContext();
        return await context.permissions
            .Include(p => p.RolesPermission)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    // ------------------------------------------------------------------
    // CreateAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task CreateAsync_WithValidPermission_ReturnsSuccessAndPersistsPermission()
    {
        var permission = new Permission(UniqueTitle(), "Integration test permission");

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);
            var result = await repo.CreateAsync(permission);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        var saved = await LoadPermissionAsync(permission.Id);
        Assert.IsNotNull(saved);
        Assert.AreEqual(permission.Title, saved.Title);
        Assert.AreEqual(permission.Description, saved.Description);
        Assert.IsEmpty(saved.RolesPermission);
    }

    [TestMethod]
    public async Task CreateAsync_WhenPermissionAlreadyExists_ThrowsDbUpdateException()
    {
        // Same Id inserted twice -> PK violation (the same error we debugged earlier in UserRepositoryTests).
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        await Assert.ThrowsExactlyAsync<DbUpdateException>(
            () => repo.CreateAsync(seeded));
    }

    // ------------------------------------------------------------------
    // UpdateAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task UpdateAsync_WhenPermissionExists_UpdatesTitleAndDescription()
    {
        var seeded = await SeedPermissionAsync();
        var newTitle = UniqueTitle("Updated");
        var updated = new Permission(newTitle, "Updated description");

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);
            var result = await repo.UpdateAsync(seeded.Id, updated);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        var saved = await LoadPermissionAsync(seeded.Id);
        Assert.IsNotNull(saved);
        Assert.AreEqual(newTitle, saved.Title);
        Assert.AreEqual("Updated description", saved.Description);
    }

    [TestMethod]
    public async Task UpdateAsync_KeepsOriginalId_AndDoesNotCreateNewRow()
    {
        // The repository copies Title/Description from the argument; it must NOT take its Id.
        var seeded = await SeedPermissionAsync();
        var updated = new Permission(UniqueTitle("Updated"), "Updated description");

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);
            await repo.UpdateAsync(seeded.Id, updated);
        }

        Assert.IsNotNull(await LoadPermissionAsync(seeded.Id));
        Assert.IsNull(await LoadPermissionAsync(updated.Id));
    }

    [TestMethod]
    public async Task UpdateAsync_DoesNotAffectOtherPermissions()
    {
        var target = await SeedPermissionAsync();
        var other = await SeedPermissionAsync();
        var updated = new Permission(UniqueTitle("Updated"), "Updated description");

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);
            await repo.UpdateAsync(target.Id, updated);
        }

        var savedOther = await LoadPermissionAsync(other.Id);
        Assert.IsNotNull(savedOther);
        Assert.AreEqual(other.Title, savedOther.Title);
        Assert.AreEqual(other.Description, savedOther.Description);
    }

    [TestMethod]
    public async Task UpdateAsync_WhenPermissionDoesNotExist_ReturnsNotFound()
    {
        var updated = new Permission(UniqueTitle("Updated"), "Updated description");

        await using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        var result = await repo.UpdateAsync(Guid.NewGuid(), updated);

        Assert.AreEqual(EnRepositoryResults.NotFound, result);
    }

    [TestMethod]
    public async Task UpdateAsync_WhenPermissionArgumentIsNull_ThrowsArgumentNullException()
    {
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            () => repo.UpdateAsync(seeded.Id, null!));
    }

    // ------------------------------------------------------------------
    // DeleteAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task DeleteAsync_WhenPermissionExists_ReturnsSuccessAndRemovesPermission()
    {
        var seeded = await SeedPermissionAsync();

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);
            var result = await repo.DeleteAsync(seeded.Id);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        Assert.IsNull(await LoadPermissionAsync(seeded.Id));
    }

    [TestMethod]
    public async Task DeleteAsync_DoesNotRemoveOtherPermissions()
    {
        var target = await SeedPermissionAsync();
        var other = await SeedPermissionAsync();

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);
            await repo.DeleteAsync(target.Id);
        }

        Assert.IsNull(await LoadPermissionAsync(target.Id));
        Assert.IsNotNull(await LoadPermissionAsync(other.Id));
    }

    [TestMethod]
    public async Task DeleteAsync_WhenPermissionDoesNotExist_ReturnsNotFound()
    {
        await using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        var result = await repo.DeleteAsync(Guid.NewGuid());

        Assert.AreEqual(EnRepositoryResults.NotFound, result);
    }
}