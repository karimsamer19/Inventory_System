using Microsoft.EntityFrameworkCore;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using UserModuleTests.IntegrationTests.Fixtures;

namespace UserModuleTests.IntegrationTests.Infrastructure.Repositories;

[TestClass]
public class RoleRepositoryTests
{
    // ÙƒÙ„ ØªÙŠØ³Øª Ø¨ÙŠØ´ØªØºÙ„ Ø¹Ù„Ù‰ context Ø¬Ø¯ÙŠØ¯ Ø¹Ø´Ø§Ù† Ù†ØªØ£ÙƒØ¯ Ø¥Ù† Ø§Ù„Ù€ Include Ø´ØºØ§Ù„ ÙØ¹Ù„Ø§Ù‹
    // ÙˆÙ…Ø´ Ø¨ÙŠØ±Ø¬Ø¹ Ù…Ù† Ø§Ù„Ù€ change tracker cache.
    private static UserDbContext NewContext() => new(AssemblyFixture.Options);

    // Ø¹Ù†Ø§ÙˆÙŠÙ† unique Ù„ÙƒÙ„ ØªÙŠØ³ØªØŒ Ù„Ø£Ù† Ø§Ù„Ù€ DB Ù…Ø´ØªØ±ÙƒØ© Ø¹Ù„Ù‰ Ù…Ø³ØªÙˆÙ‰ Ø§Ù„Ù€ Assembly.
    private static string UniqueTitle(string prefix = "Role") => $"{prefix}_{Guid.NewGuid():N}";

    // Ø¹Ø¯Ù‘Ù„ Ø§Ù„Ø¯Ø§Ù„Ø© Ø¯ÙŠ Ø­Ø³Ø¨ Ø§Ù„Ù€ constructor Ø§Ù„ÙØ¹Ù„ÙŠ Ù„Ù„Ù€ Permission Ø¹Ù†Ø¯Ùƒ.
    private static Permission BuildPermission()
    {
        return new Permission(UniqueTitle("Permission"), "Integration test permission");
    }

    private static async Task<Role> SeedRoleAsync(string title, int permissionsCount = 0)
    {
        await using var context = NewContext();

        var role = new Role(title, "Integration test role");
        for (var i = 0; i < permissionsCount; i++)
        {
            var permission = BuildPermission();
            context.Permissions.Add(permission);
            role.AddPermission(permission.Id);
        }

        context.roles.Add(role);
        await context.SaveChangesAsync();
        return role;
    }

    // ------------------------------------------------------------------
    // GetAllAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task GetAllAsync_ReturnsSeededRoles()
    {
        var first = await SeedRoleAsync(UniqueTitle());
        var second = await SeedRoleAsync(UniqueTitle());

        await using var context = NewContext();
        var repo = new RoleRepository(context);

        var result = await repo.GetAllAsync();

        Assert.IsTrue(result.Any(r => r.Id == first.Id));
        Assert.IsTrue(result.Any(r => r.Id == second.Id));
    }

    [TestMethod]
    public async Task GetAllAsync_IncludesRolePermissions()
    {
        var seeded = await SeedRoleAsync(UniqueTitle(), permissionsCount: 3);

        await using var context = NewContext();
        var repo = new RoleRepository(context);

        var result = await repo.GetAllAsync();

        var role = result.Single(r => r.Id == seeded.Id);
        Assert.HasCount(3, role.RolePermissions);
    }

    [TestMethod]
    public async Task GetAllAsync_WhenTokenIsCancelled_ThrowsOperationCanceledException()
    {
        await using var context = NewContext();
        var repo = new RoleRepository(context);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            () => repo.GetAllAsync(cts.Token));
    }

    // ------------------------------------------------------------------
    // GetAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task GetAsync_WhenRoleExists_ReturnsRoleWithPermissions()
    {
        var seeded = await SeedRoleAsync(UniqueTitle(), permissionsCount: 2);

        await using var context = NewContext();
        var repo = new RoleRepository(context);

        var result = await repo.GetAsync(seeded.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(seeded.Id, result.Id);
        Assert.AreEqual(seeded.Title, result.Title);
        Assert.HasCount(2, result.RolePermissions);
    }

    [TestMethod]
    public async Task GetAsync_WhenRoleDoesNotExist_ReturnsNull()
    {
        await using var context = NewContext();
        var repo = new RoleRepository(context);

        var result = await repo.GetAsync(Guid.NewGuid());

        Assert.IsNull(result);
    }

    // ------------------------------------------------------------------
    // GetByTitleAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task GetByTitleAsync_WhenRoleExists_ReturnsRoleWithPermissions()
    {
        var title = UniqueTitle();
        var seeded = await SeedRoleAsync(title, permissionsCount: 2);

        await using var context = NewContext();
        var repo = new RoleRepository(context);

        var result = await repo.GetByTitleAsync(title);

        Assert.IsNotNull(result);
        Assert.AreEqual(seeded.Id, result.Id);
        Assert.HasCount(2, result.RolePermissions);
    }

    [TestMethod]
    public async Task GetByTitleAsync_WhenRoleDoesNotExist_ReturnsNull()
    {
        await using var context = NewContext();
        var repo = new RoleRepository(context);

        var result = await repo.GetByTitleAsync(UniqueTitle("Missing"));

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetByTitleAsync_IsCaseSensitive()
    {
        // Postgres Ø¨ÙŠØ¹Ù…Ù„ string comparison Ø­Ø³Ø§Ø³ Ù„Ø­Ø§Ù„Ø© Ø§Ù„Ø­Ø±ÙˆÙ by default.
        var title = UniqueTitle("Admin");
        await SeedRoleAsync(title);

        await using var context = NewContext();
        var repo = new RoleRepository(context);

        var result = await repo.GetByTitleAsync(title.ToUpperInvariant());

        Assert.IsNull(result);
    }

    // ------------------------------------------------------------------
    // ExistsByTitleAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task ExistsByTitleAsync_WhenRoleExists_ReturnsTrue()
    {
        var title = UniqueTitle();
        await SeedRoleAsync(title);

        await using var context = NewContext();
        var repo = new RoleRepository(context);

        var result = await repo.ExistsByTitleAsync(title);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task ExistsByTitleAsync_WhenRoleDoesNotExist_ReturnsFalse()
    {
        await using var context = NewContext();
        var repo = new RoleRepository(context);

        var result = await repo.ExistsByTitleAsync(UniqueTitle("Missing"));

        Assert.IsFalse(result);
    }
}