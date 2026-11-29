
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.UnitTests.Domain.Entities;

[TestClass]
public class RolePermissionTests
{
    private readonly Guid _roleId = Guid.NewGuid();
    private readonly Guid _permissionId = Guid.NewGuid();

    // Constructor Tests

    [TestMethod]
    public void Constructor_ShouldCreateRolePermission_WhenParametersAreValid()
    {
        // Act
        var rolePermission = new RolePermission(_roleId, _permissionId);

        // Assert
        Assert.IsNotNull(rolePermission);
        Assert.AreNotEqual(Guid.Empty, rolePermission.Id);
        Assert.AreEqual(_roleId, rolePermission.RoleId);
        Assert.AreEqual(_permissionId, rolePermission.PermissionId);
    }

    [TestMethod]
    public void Constructor_ShouldSetStatusToInactive_WhenCreated()
    {
        // Act
        var rolePermission = new RolePermission(_roleId, _permissionId);

        // Assert
        Assert.AreEqual(PermissionStatus.InActive, rolePermission.Status);
    }

    [TestMethod]
    public void Constructor_ShouldThrowArgumentException_WhenRoleIdIsEmpty()
    {
        // Act & Assert
        var exception = Assert.ThrowsExactly<ArgumentException>(
            () => new RolePermission(Guid.Empty, _permissionId)
        );

        Assert.AreEqual("roleId", exception.ParamName);
        StringAssert.Contains(exception.Message, "RoleId cannot be empty.");
    }

    [TestMethod]
    public void Constructor_ShouldThrowArgumentException_WhenPermissionIdIsEmpty()
    {
        // Act & Assert
        var exception = Assert.ThrowsExactly<ArgumentException>(
            () => new RolePermission(_roleId, Guid.Empty)
        );

        Assert.AreEqual("permissionId", exception.ParamName);
        StringAssert.Contains(exception.Message, "PermissionId cannot be empty.");
    }

    // Activate Tests

    [TestMethod]
    public void Activate_ShouldSetStatusToActive()
    {
        // Arrange
        var rolePermission = new RolePermission(_roleId, _permissionId);

        // Act
        rolePermission.Activate();

        // Assert
        Assert.AreEqual(PermissionStatus.Active, rolePermission.Status);
    }

    [TestMethod]
    public void Activate_ShouldMakeIsActiveReturnTrue()
    {
        // Arrange
        var rolePermission = new RolePermission(_roleId, _permissionId);

        // Act
        rolePermission.Activate();

        // Assert
        Assert.IsTrue(rolePermission.IsActive);
    }

    // Deactivate Tests

    [TestMethod]
    public void Deactivate_ShouldSetStatusToInactive()
    {
        // Arrange
        var rolePermission = new RolePermission(_roleId, _permissionId);
        rolePermission.Activate();

        // Act
        rolePermission.Deactivate();

        // Assert
        Assert.AreEqual(PermissionStatus.InActive, rolePermission.Status);
    }

    [TestMethod]
    public void Deactivate_ShouldMakeIsActiveReturnFalse()
    {
        // Arrange
        var rolePermission = new RolePermission(_roleId, _permissionId);
        rolePermission.Activate();

        // Act
        rolePermission.Deactivate();

        // Assert
        Assert.IsFalse(rolePermission.IsActive);
    }

    // Business Query Tests

    [TestMethod]
    public void IsActive_ShouldReturnFalse_WhenStatusIsInactive()
    {
        // Arrange
        var rolePermission = new RolePermission(_roleId, _permissionId);

        // Act
        var result = rolePermission.IsActive;

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsActive_ShouldReturnTrue_WhenStatusIsActive()
    {
        // Arrange
        var rolePermission = new RolePermission(_roleId, _permissionId);
        rolePermission.Activate();

        // Act
        var result = rolePermission.IsActive;

        // Assert
        Assert.IsTrue(result);
    }

    // State Transition Tests

    [TestMethod]
    public void Activate_ShouldRemainActive_WhenCalledMultipleTimes()
    {
        // Arrange
        var rolePermission = new RolePermission(_roleId, _permissionId);

        // Act
        rolePermission.Activate();
        rolePermission.Activate();

        // Assert
        Assert.IsTrue(rolePermission.IsActive);
    }

    [TestMethod]
    public void Deactivate_ShouldRemainInactive_WhenCalledMultipleTimes()
    {
        // Arrange
        var rolePermission = new RolePermission(_roleId, _permissionId);
        rolePermission.Activate();

        // Act
        rolePermission.Deactivate();
        rolePermission.Deactivate();

        // Assert
        Assert.IsFalse(rolePermission.IsActive);
    }

    [TestMethod]
    public void RolePermission_ShouldSupportActivateAndDeactivateTransitions()
    {
        // Arrange
        var rolePermission = new RolePermission(_roleId, _permissionId);

        // Act & Assert
        Assert.IsFalse(rolePermission.IsActive);

        rolePermission.Activate();
        Assert.IsTrue(rolePermission.IsActive);

        rolePermission.Deactivate();
        Assert.IsFalse(rolePermission.IsActive);

        rolePermission.Activate();
        Assert.IsTrue(rolePermission.IsActive);
    }
}
