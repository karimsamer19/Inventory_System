using Microsoft.VisualStudio.TestTools.UnitTesting;
using UserModule.Domain.Entities;

namespace Company.TestProject1;

[TestClass]
public class TestRolePermission
{
    [TestMethod]
    public void TestRolePermissionCreation()
    {
        //Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();

        //Act
        var rolePermission = new UserModule.Domain.Entities.RolePermission(roleId, permissionId);

        //Assert
        Assert.IsNotNull(rolePermission);
        Assert.AreEqual(roleId, rolePermission.RoleId);
        Assert.AreEqual(permissionId, rolePermission.PermissionId);
    }
    [TestMethod]
    public void Should_Throw_When_RoleId_Is_Empty()
    {
        Assert.ThrowsExactly<ArgumentException>(
            () => new RolePermission(Guid.Empty, Guid.NewGuid())
        );
    }

    [TestMethod]
    public void Should_Throw_When_PermissionId_Is_Empty()
    {
        Assert.ThrowsExactly<ArgumentException>(
            () => new RolePermission(Guid.NewGuid(), Guid.Empty)
        );
    }
}
