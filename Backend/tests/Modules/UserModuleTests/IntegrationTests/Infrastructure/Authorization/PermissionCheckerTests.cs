using UserModule.Application.Authorization;
using UserModule.Infrastructure.Authorization;
using UserModuleTests.IntegrationTests.Application.Features.Authentication;

namespace UserModuleTests.IntegrationTests.Infrastructure.Authorization;

[TestClass]
public class PermissionCheckerTests : AuthenticationHandlerTestBase
{
    [TestMethod]
    public async Task HasPermissionAsync_ActiveRoleWithPermission_ReturnsTrue()
    {
        var role = await SeedRoleAsync(isActive: true, permissions: UserPermissions.UsersView);
        var user = await SeedUserWithPasswordAsync(isActive: true, roleId: role.Id);
        var checker = new PermissionChecker(Context);

        var allowed = await checker.HasPermissionAsync(user.Id, UserPermissions.UsersView);

        Assert.IsTrue(allowed);
    }

    [TestMethod]
    public async Task HasPermissionAsync_ActiveRoleWithoutPermission_ReturnsFalse()
    {
        var role = await SeedRoleAsync(isActive: true, permissions: UserPermissions.UsersView);
        var user = await SeedUserWithPasswordAsync(isActive: true, roleId: role.Id);
        var checker = new PermissionChecker(Context);

        var allowed = await checker.HasPermissionAsync(user.Id, UserPermissions.UsersDelete);

        Assert.IsFalse(allowed);
    }

    [TestMethod]
    public async Task HasPermissionAsync_InactiveRoleWithPermission_ReturnsFalse()
    {
        var role = await SeedRoleAsync(isActive: false, permissions: UserPermissions.UsersView);
        var user = await SeedUserWithPasswordAsync(isActive: true, roleId: role.Id);
        var checker = new PermissionChecker(Context);

        var allowed = await checker.HasPermissionAsync(user.Id, UserPermissions.UsersView);

        Assert.IsFalse(allowed);
    }
}
