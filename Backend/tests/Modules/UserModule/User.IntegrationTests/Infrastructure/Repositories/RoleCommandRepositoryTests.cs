using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using UserModule.IntegrationTests.Fixtures;

namespace UserModule.IntegrationTests.Repositories;

[TestClass]
public class RoleCommandRepositoryTests
{
    // context جديد لكل خطوة: الـ Arrange، الـ Act، والـ Assert كل واحد على context منفصل،
    // عشان نتأكد إن الداتا اتحفظت فعلاً في الـ DB ومش بس في الـ change tracker.
    private static UserDbContext NewContext() => new(AssemblyFixture.Options);

    private static string UniqueTitle(string prefix = "Role") => $"{prefix}_{Guid.NewGuid():N}";

    // عدّل الدالة دي حسب الـ constructor الفعلي للـ Permission عندك.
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
        context.permissions.Add(permission);
        await context.SaveChangesAsync();
        return permission;
    }

    private static async Task<(Role Role, Permission Permission)> SeedRoleWithPermissionAsync()
    {
        await using var context = NewContext();

        var permission = BuildPermission();
        var role = new Role(UniqueTitle(), "Integration test role");
        role.AddPermission(permission.Id);

        context.permissions.Add(permission);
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

    // ------------------------------------------------------------------
    // CreateAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task CreateAsync_WithValidRole_ReturnsSuccessAndPersistsRole()
    {
        var role = new Role(UniqueTitle(), "Integration test role");

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);
            var result = await repo.CreateAsync(role);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        var saved = await LoadRoleAsync(role.Id);
        Assert.IsNotNull(saved);
        Assert.AreEqual(role.Title, saved.Title);
        Assert.AreEqual(role.Description, saved.Description);
        Assert.AreEqual(RoleStatus.InActive, saved.Status);
    }

    // ------------------------------------------------------------------
    // UpdateAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task UpdateAsync_WhenRoleExists_UpdatesTitleAndDescription()
    {
        var seeded = await SeedRoleAsync();
        var newTitle = UniqueTitle("Updated");
        var updated = new Role(newTitle, "Updated description");

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);
            var result = await repo.UpdateAsync(seeded.Id, updated);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        var saved = await LoadRoleAsync(seeded.Id);
        Assert.IsNotNull(saved);
        Assert.AreEqual(newTitle, saved.Title);
        Assert.AreEqual("Updated description", saved.Description);
    }

    [TestMethod]
    public async Task UpdateAsync_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var updated = new Role(UniqueTitle("Updated"), "Updated description");

        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        var result = await repo.UpdateAsync(Guid.NewGuid(), updated);

        Assert.AreEqual(EnRepositoryResults.NotFound, result);
    }

    [TestMethod]
    public async Task UpdateAsync_WhenRoleArgumentIsNull_ThrowsArgumentNullException()
    {
        var seeded = await SeedRoleAsync();

        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            () => repo.UpdateAsync(seeded.Id, null!));
    }

    // ------------------------------------------------------------------
    // UpdateStatusAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task UpdateStatusAsync_ToActive_ActivatesRole()
    {
        var seeded = await SeedRoleAsync(); // الـ default: InActive

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);
            var result = await repo.UpdateStatusAsync(seeded.Id, RoleStatus.Active);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        var saved = await LoadRoleAsync(seeded.Id);
        Assert.IsNotNull(saved);
        Assert.AreEqual(RoleStatus.Active, saved.Status);
    }

    [TestMethod]
    public async Task UpdateStatusAsync_ToInActive_DeactivatesRole()
    {
        var seeded = await SeedRoleAsync();

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);
            await repo.UpdateStatusAsync(seeded.Id, RoleStatus.Active);
        }

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);
            var result = await repo.UpdateStatusAsync(seeded.Id, RoleStatus.InActive);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        var saved = await LoadRoleAsync(seeded.Id);
        Assert.IsNotNull(saved);
        Assert.AreEqual(RoleStatus.InActive, saved.Status);
    }

    [TestMethod]
    public async Task UpdateStatusAsync_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        var result = await repo.UpdateStatusAsync(Guid.NewGuid(), RoleStatus.Active);

        Assert.AreEqual(EnRepositoryResults.NotFound, result);
    }

    [TestMethod]
    public async Task UpdateStatusAsync_WithUndefinedStatus_ThrowsArgumentOutOfRangeException()
    {
        var seeded = await SeedRoleAsync();

        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(
            () => repo.UpdateStatusAsync(seeded.Id, (RoleStatus)999));
    }

    // ------------------------------------------------------------------
    // DeleteAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task DeleteAsync_WhenRoleExists_ReturnsSuccessAndRemovesRole()
    {
        var seeded = await SeedRoleAsync();

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);
            var result = await repo.DeleteAsync(seeded.Id);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        Assert.IsNull(await LoadRoleAsync(seeded.Id));
    }

    [TestMethod]
    public async Task DeleteAsync_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        var result = await repo.DeleteAsync(Guid.NewGuid());

        Assert.AreEqual(EnRepositoryResults.NotFound, result);
    }

    // ------------------------------------------------------------------
    // AddPermissionAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task AddPermissionAsync_WithExistingRoleAndPermission_AddsPermission()
    {
        var role = await SeedRoleAsync();
        var permission = await SeedPermissionAsync();

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);
            var result = await repo.AddPermissionAsync(role.Id, permission.Id);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        var saved = await LoadRoleAsync(role.Id);
        Assert.IsNotNull(saved);
        Assert.HasCount(1, saved.RolePermissions);
        Assert.AreEqual(permission.Id, saved.RolePermissions.Single().PermissionId);
    }

    [TestMethod]
    public async Task AddPermissionAsync_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var permission = await SeedPermissionAsync();

        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        var result = await repo.AddPermissionAsync(Guid.NewGuid(), permission.Id);

        Assert.AreEqual(EnRepositoryResults.NotFound, result);
    }

    [TestMethod]
    public async Task AddPermissionAsync_WhenPermissionAlreadyAssigned_Throws()
    {
        var (role, permission) = await SeedRoleWithPermissionAsync();

        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        // الـ exception بييجي من الـ domain (RoleErrors.PermissionAlreadyAssigned)
        // لو عندك نوع محدد للـ exception استبدل Exception بيه.
        await Assert.ThrowsAsync<Exception>(
            () => repo.AddPermissionAsync(role.Id, permission.Id));
    }

    [TestMethod]
    public async Task AddPermissionAsync_WhenPermissionDoesNotExistInDb_ThrowsDbUpdateException()
    {
        // الـ domain مش بيعرف يتأكد إن الـ Permission موجود، فالـ FK في الـ DB هو اللي بيرفض.
        var role = await SeedRoleAsync();

        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        await Assert.ThrowsExactlyAsync<DbUpdateException>(
            () => repo.AddPermissionAsync(role.Id, Guid.NewGuid()));
    }

    // ------------------------------------------------------------------
    // RemovePermissionAsync
    // ------------------------------------------------------------------

    [TestMethod]
    public async Task RemovePermissionAsync_WhenPermissionAssigned_RemovesIt()
    {
        var (role, permission) = await SeedRoleWithPermissionAsync();

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);
            var result = await repo.RemovePermissionAsync(role.Id, permission.Id);

            Assert.AreEqual(EnRepositoryResults.Success, result);
        }

        var saved = await LoadRoleAsync(role.Id);
        Assert.IsNotNull(saved);
        Assert.IsEmpty(saved.RolePermissions);
    }

    [TestMethod]
    public async Task RemovePermissionAsync_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        var result = await repo.RemovePermissionAsync(Guid.NewGuid(), Guid.NewGuid());

        Assert.AreEqual(EnRepositoryResults.NotFound, result);
    }

    [TestMethod]
    public async Task RemovePermissionAsync_WhenPermissionNotAssigned_Throws()
    {
        var role = await SeedRoleAsync();

        await using var context = NewContext();
        var repo = new RoleCommandRepository(context);

        // RoleErrors.PermissionNotAssigned من الـ domain
        await Assert.ThrowsAsync<Exception>(
            () => repo.RemovePermissionAsync(role.Id, Guid.NewGuid()));
    }
}