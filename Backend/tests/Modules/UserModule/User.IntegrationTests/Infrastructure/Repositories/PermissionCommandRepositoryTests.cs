
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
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

    private static async Task<Permission> SeedPermissionAsync(string? title = null)
    {
        await using var context = NewContext();

        var permission = new Permission(
            title ?? UniqueTitle(),
            "Integration test permission");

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

    // ---------------- CreateAsync ----------------

    [TestMethod]
    public async Task CreateAsync_WithValidPermission_ReturnsSuccessAndPersistsPermission()
    {
        var permission = new Permission(
            UniqueTitle(),
            "Integration test permission");

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);

            var result = await repo.CreateAsync(permission);

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
            Assert.IsEmpty(result.Errors);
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
        var seeded = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        await Assert.ThrowsExactlyAsync<DbUpdateException>(
            () => repo.CreateAsync(seeded));
    }

    // ---------------- UpdateAsync ----------------

    [TestMethod]
    public async Task UpdateAsync_WhenPermissionExists_UpdatesTitleAndDescription()
    {
        var seeded = await SeedPermissionAsync();

        var newTitle = UniqueTitle("Updated");
        const string newDescription = "Updated description";

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);

            // Get tracked entity
            var permission = await context.permissions.FindAsync([seeded.Id]);

            Assert.IsNotNull(permission);

            // Apply domain updates
            permission.UpdateTitle(newTitle);
            permission.UpdateDescription(newDescription);

            var result = await repo.UpdateAsync(permission);

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
            Assert.IsEmpty(result.Errors);
        }

        var saved = await LoadPermissionAsync(seeded.Id);

        Assert.IsNotNull(saved);
        Assert.AreEqual(newTitle, saved.Title);
        Assert.AreEqual(newDescription, saved.Description);
    }

    [TestMethod]
    public async Task UpdateAsync_KeepsOriginalId_AndDoesNotCreateNewRow()
    {
        var seeded = await SeedPermissionAsync();

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);

            var permission = await context.permissions.FindAsync([seeded.Id]);

            Assert.IsNotNull(permission);

            permission.UpdateTitle(UniqueTitle("Updated"));
            permission.UpdateDescription("Updated description");

            await repo.UpdateAsync(permission);
        }

        Assert.IsNotNull(await LoadPermissionAsync(seeded.Id));
    }

    [TestMethod]
    public async Task UpdateAsync_DoesNotAffectOtherPermissions()
    {
        var target = await SeedPermissionAsync();
        var other = await SeedPermissionAsync();

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);

            var permission = await context.permissions.FindAsync([target.Id]);

            Assert.IsNotNull(permission);

            permission.UpdateTitle(UniqueTitle("Updated"));
            permission.UpdateDescription("Updated description");

            await repo.UpdateAsync(permission);
        }

        var savedOther = await LoadPermissionAsync(other.Id);

        Assert.IsNotNull(savedOther);
        Assert.AreEqual(other.Title, savedOther.Title);
        Assert.AreEqual(other.Description, savedOther.Description);
    }

    [TestMethod]
    public async Task UpdateAsync_WhenPermissionArgumentIsNull_ThrowsArgumentNullException()
    {
        await using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            () => repo.UpdateAsync(null!));
    }

    // ---------------- DeleteAsync ----------------

    [TestMethod]
    public async Task DeleteAsync_WhenPermissionExists_ReturnsSuccessAndRemovesPermission()
    {
        var seeded = await SeedPermissionAsync();

        await using (var context = NewContext())
        {
            var repo = new PermissionCommandRepository(context);

            // Get tracked entity
            var permission = await context.permissions.FindAsync([seeded.Id]);

            Assert.IsNotNull(permission);

            var result = await repo.DeleteAsync(permission);

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
            Assert.IsEmpty(result.Errors);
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

            var permission = await context.permissions.FindAsync([target.Id]);

            Assert.IsNotNull(permission);

            await repo.DeleteAsync(permission);
        }

        Assert.IsNull(await LoadPermissionAsync(target.Id));
        Assert.IsNotNull(await LoadPermissionAsync(other.Id));
    }

    [TestMethod]
    public async Task DeleteAsync_WhenPermissionArgumentIsNull_ThrowsArgumentNullException()
    {
        await using var context = NewContext();
        var repo = new PermissionCommandRepository(context);

        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            () => repo.DeleteAsync(null!));
    }
}
