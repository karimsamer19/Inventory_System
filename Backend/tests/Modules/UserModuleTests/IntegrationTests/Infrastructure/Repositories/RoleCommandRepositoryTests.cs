
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using UserModuleTests.IntegrationTests.Fixtures;

namespace UserModuleTests.IntegrationTests.Infrastructure.Repositories;

[TestClass]
public class RoleCommandRepositoryTests
{
    // Context Ø¬Ø¯ÙŠØ¯ Ù„ÙƒÙ„ Ø®Ø·ÙˆØ© Ø¹Ø´Ø§Ù† Ù†ØªØ£ÙƒØ¯ Ø¥Ù† Ø§Ù„Ø¨ÙŠØ§Ù†Ø§Øª Ø§ØªØ­ÙØ¸Øª ÙØ¹Ù„Ø§Ù‹ ÙÙŠ DB.
    private static UserDbContext NewContext() => new(AssemblyFixture.Options);

    private static string UniqueTitle(string prefix = "Role") =>
        $"{prefix}_{Guid.NewGuid():N}";

    private static Permission BuildPermission()
    {
        return new Permission(UniqueTitle("Permission"), "Integration test permission");
    }

    private static async Task<Role> SeedRoleAsync(string? title = null)
    {
        await using var context = NewContext();

        var role = new Role(title ?? UniqueTitle(), "Integration test role");

        context.roles.Add(role);
        await context.SaveChangesAsync();

        return role;
    }

    private static async Task<Permission> SeedPermissionAsync()
    {
        await using var context = NewContext();

        var permission = BuildPermission();

        context.Permissions.Add(permission);
        await context.SaveChangesAsync();

        return permission;
    }

    private static async Task<(Role Role, Permission Permission)> SeedRoleWithPermissionAsync()
    {
        await using var context = NewContext();

        var permission = BuildPermission();
        var role = new Role(UniqueTitle(), "Integration test role");

        role.AddPermission(permission.Id);

        context.Permissions.Add(permission);
        context.roles.Add(role);

        await context.SaveChangesAsync();

        return (role, permission);
    }

    private static async Task<Role?> LoadRoleAsync(Guid id)
    {
        await using var context = NewContext();

        return await context.roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    // ---------------- Add ----------------

    [TestMethod]
    public async Task Add_ThenSaveChanges_PersistsRole()
    {
        var role = new Role(UniqueTitle(), "Integration test role");

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);

            repo.Add(role);
            await context.SaveChangesAsync();
        }

        var saved = await LoadRoleAsync(role.Id);

        Assert.IsNotNull(saved);
        Assert.AreEqual(role.Title, saved.Title);
        Assert.AreEqual(role.Description, saved.Description);
        Assert.AreEqual(RoleStatus.InActive, saved.Status);
    }

    [TestMethod]
    public async Task Add_WithoutSaveChanges_DoesNotPersistRole()
    {
        var role = new Role(UniqueTitle(), "Integration test role");

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);

            repo.Add(role);
        }

        Assert.IsNull(await LoadRoleAsync(role.Id));
    }

    [TestMethod]
    public void Add_WhenRoleIsNull_ThrowsArgumentNullException()
    {
        using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        Assert.ThrowsExactly<ArgumentNullException>(() => repo.Add(null!));
    }
    // ---------------- Remove ----------------

    [TestMethod]
    public async Task Remove_ThenSaveChanges_DeletesRole()
    {
        var seeded = await SeedRoleAsync();

        await using (var context = NewContext())
        {
            var trackedRole = await context.roles.FindAsync([seeded.Id]);
            Assert.IsNotNull(trackedRole);

            var repo = new RoleCommandRepository(context);

            repo.Remove(trackedRole);
            await context.SaveChangesAsync();
        }

        Assert.IsNull(await LoadRoleAsync(seeded.Id));
    }

    [TestMethod]
    public async Task Remove_WithoutSaveChanges_DoesNotDeleteRole()
    {
        var seeded = await SeedRoleAsync();

        await using (var context = NewContext())
        {
            var trackedRole = await context.roles.FindAsync([seeded.Id]);
            Assert.IsNotNull(trackedRole);

            var repo = new RoleCommandRepository(context);

            repo.Remove(trackedRole);
        }

        Assert.IsNotNull(await LoadRoleAsync(seeded.Id));
    }

    [TestMethod]
    public void Remove_WhenRoleIsNull_ThrowsArgumentNullException()
    {
        using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        Assert.ThrowsExactly<ArgumentNullException>(() => repo.Remove(null!));
    }
    // ---------------- RemovePermissionAsync ----------------
}
