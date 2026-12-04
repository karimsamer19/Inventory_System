
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using Tests.Modules.UserModule.IntegrationTests.Fixtures;

namespace Tests.Modules.UserModule.IntegrationTests.Infrastructure.Repositories;

[TestClass]
public class RoleCommandRepositoryTests
{
    // Context جديد لكل خطوة عشان نتأكد إن البيانات اتحفظت فعلاً في DB.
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

    // ---------------- CreateAsync ----------------

    [TestMethod]
    public async Task CreateAsync_WithValidRole_ReturnsSuccessAndPersistsRole()
    {
        var role = new Role(UniqueTitle(), "Integration test role");

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);

            var result = await repo.CreateAsync(role);

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
            Assert.IsEmpty(result.Errors);
        }

        var saved = await LoadRoleAsync(role.Id);

        Assert.IsNotNull(saved);
        Assert.AreEqual(role.Title, saved.Title);
        Assert.AreEqual(role.Description, saved.Description);
        Assert.AreEqual(RoleStatus.InActive, saved.Status);
    }

    // ---------------- UpdateAsync ----------------

    [TestMethod]
    public async Task UpdateAsync_WhenRoleExists_UpdatesTitleAndDescription()
    {
        var seeded = await SeedRoleAsync();

        var newTitle = UniqueTitle("Updated");
        const string newDescription = "Updated description";

        await using (var context = NewContext())
        {
            // تحميل الـ Role من نفس الـ Context المستخدم في الـ Repository.
            var trackedRole = await context.roles.FindAsync([seeded.Id]);

            Assert.IsNotNull(trackedRole);

            // تطبيق التعديلات من خلال الـ Domain Entity.
            trackedRole.UpdateTitle(newTitle);
            trackedRole.UpdateDescription(newDescription);

            var repo = new RoleCommandRepository(context);

            var result = await repo.UpdateAsync(trackedRole);

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
            Assert.IsEmpty(result.Errors);
        }

        // التأكد من الحفظ باستخدام Context جديد.
        var saved = await LoadRoleAsync(seeded.Id);

        Assert.IsNotNull(saved);
        Assert.AreEqual(newTitle, saved.Title);
        Assert.AreEqual(newDescription, saved.Description);
    }

    [TestMethod]
    public async Task UpdateAsync_WhenRoleArgumentIsNull_ThrowsArgumentNullException()
    {
        await using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            () => repo.UpdateAsync(null!));
    }

    // ---------------- UpdateStatusAsync ----------------

    [TestMethod]
    public async Task UpdateStatusAsync_ToActive_ActivatesRole()
    {
        var seeded = await SeedRoleAsync();

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);

            var result = await repo.UpdateStatusAsync(seeded.Id, RoleStatus.Active);

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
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

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
        }

        var saved = await LoadRoleAsync(seeded.Id);

        Assert.IsNotNull(saved);
        Assert.AreEqual(RoleStatus.InActive, saved.Status);
    }

    [TestMethod]
    public async Task UpdateStatusAsync_WhenRoleDoesNotExist_ReturnsNotFoundFailure()
    {
        await using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        var result = await repo.UpdateStatusAsync(Guid.NewGuid(), RoleStatus.Active);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual("Role Not Found", Assert.ContainsSingle(result.Errors));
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

    // ---------------- DeleteAsync ----------------

    [TestMethod]
    public async Task DeleteAsync_WhenRoleExists_ReturnsSuccessAndRemovesRole()
    {
        var seeded = await SeedRoleAsync();

        await using (var context = NewContext())
        {
            // تحميل الـ Role كـ Tracked Entity.
            var trackedRole = await context.roles.FindAsync([seeded.Id]);

            Assert.IsNotNull(trackedRole);

            var repo = new RoleCommandRepository(context);

            var result = await repo.DeleteAsync(trackedRole);

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
            Assert.IsEmpty(result.Errors);
        }

        // التأكد من الحذف باستخدام Context جديد.
        Assert.IsNull(await LoadRoleAsync(seeded.Id));
    }

    [TestMethod]
    public async Task DeleteAsync_WhenRoleArgumentIsNull_ThrowsArgumentNullException()
    {
        await using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            () => repo.DeleteAsync(null!));
    }

    // ---------------- AddPermissionAsync ----------------

    [TestMethod]
    public async Task AddPermissionAsync_WithExistingRoleAndPermission_AddsPermission()
    {
        var role = await SeedRoleAsync();
        var permission = await SeedPermissionAsync();

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);

            var result = await repo.AddPermissionAsync(role.Id, permission.Id);

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
        }

        var saved = await LoadRoleAsync(role.Id);

        Assert.IsNotNull(saved);
        Assert.HasCount(1, saved.RolePermissions);
        Assert.AreEqual(permission.Id, saved.RolePermissions.Single().PermissionId);
    }

    [TestMethod]
    public async Task AddPermissionAsync_WhenRoleDoesNotExist_ReturnsNotFoundFailure()
    {
        var permission = await SeedPermissionAsync();

        await using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        var result = await repo.AddPermissionAsync(Guid.NewGuid(), permission.Id);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual("Role Not Found", Assert.ContainsSingle(result.Errors));
    }

    [TestMethod]
    public async Task AddPermissionAsync_WhenPermissionAlreadyAssigned_Throws()
    {
        var (role, permission) = await SeedRoleWithPermissionAsync();

        await using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        // الـ Exception بييجي من الـ Domain.
        await Assert.ThrowsAsync<Exception>(
            () => repo.AddPermissionAsync(role.Id, permission.Id));
    }

    [TestMethod]
    public async Task AddPermissionAsync_WhenPermissionDoesNotExistInDb_ThrowsDbUpdateException()
    {
        var role = await SeedRoleAsync();

        await using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        // الـ Foreign Key في DB هو اللي بيرفض الـ Permission غير الموجودة.
        await Assert.ThrowsExactlyAsync<DbUpdateException>(
            () => repo.AddPermissionAsync(role.Id, Guid.NewGuid()));
    }

    // ---------------- RemovePermissionAsync ----------------

    [TestMethod]
    public async Task RemovePermissionAsync_WhenPermissionAssigned_RemovesIt()
    {
        var (role, permission) = await SeedRoleWithPermissionAsync();

        await using (var context = NewContext())
        {
            var repo = new RoleCommandRepository(context);

            var result = await repo.RemovePermissionAsync(role.Id, permission.Id);

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(EnOpreationResults.Success, result.Status);
        }

        var saved = await LoadRoleAsync(role.Id);

        Assert.IsNotNull(saved);
        Assert.IsEmpty(saved.RolePermissions);
    }

    [TestMethod]
    public async Task RemovePermissionAsync_WhenRoleDoesNotExist_ReturnsNotFoundFailure()
    {
        await using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        var result = await repo.RemovePermissionAsync(Guid.NewGuid(), Guid.NewGuid());

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual("Role Not Found", Assert.ContainsSingle(result.Errors));
    }

    [TestMethod]
    public async Task RemovePermissionAsync_WhenPermissionNotAssigned_Throws()
    {
        var role = await SeedRoleAsync();

        await using var context = NewContext();

        var repo = new RoleCommandRepository(context);

        // RoleErrors.PermissionNotAssigned من الـ Domain.
        await Assert.ThrowsAsync<Exception>(
            () => repo.RemovePermissionAsync(role.Id, Guid.NewGuid()));
    }
}
