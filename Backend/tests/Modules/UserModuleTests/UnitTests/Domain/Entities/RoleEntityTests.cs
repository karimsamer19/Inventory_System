
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;
using UserModule.Domain.Errors;

namespace UserModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class RoleEntityTests
{
    private const string ValidTitle = "Admin";
    private const string ValidDescription = "Administrator role with full permissions";

    // -----------------------------------------
    // Constructor Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldCreateRole_WhenParametersAreValid()
    {
        // Arrange & Act
        var role = new Role(ValidTitle, ValidDescription);

        // Assert
        Assert.AreNotEqual(Guid.Empty, role.Id);
        Assert.AreEqual(ValidTitle, role.Title);
        Assert.AreEqual(ValidDescription, role.Description);
        Assert.IsFalse(role.IsActive);
        Assert.IsNotNull(role.Permissions);
        Assert.IsEmpty(role.Permissions);
    }

    [TestMethod]
    public void Constructor_ShouldTrimTitleAndDescription()
    {
        // Arrange & Act
        var role = new Role(
            "  Admin  ",
            "  Administrator role with full permissions  "
        );

        // Assert
        Assert.AreEqual(ValidTitle, role.Title);
        Assert.AreEqual(ValidDescription, role.Description);
    }

    // -----------------------------------------
    // Title Validation Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldAcceptTitleAtMinimumLength()
    {
        // Arrange & Act
        var role = new Role("ABC", ValidDescription);

        // Assert
        Assert.AreEqual("ABC", role.Title);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptTitleAtMaximumLength()
    {
        // Arrange
        string title = new('A', 50);

        // Act
        var role = new Role(title, ValidDescription);

        // Assert
        Assert.AreEqual(50, role.Title.Length);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("A")]
    [DataRow("AB")]
    [DataRow(null)]
    public void Constructor_ShouldThrowDomainException_WhenTitleIsInvalid(
        string? title)
    {
        // Act & Assert
        Assert.Throws<DomainException>(
            () => new Role(title!, ValidDescription)
        );
    }

    [TestMethod]
    public void Constructor_ShouldThrowDomainException_WhenTitleExceedsMaximumLength()
    {
        // Arrange
        string title = new('A', 51);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => new Role(title, ValidDescription)
        );
    }

    // -----------------------------------------
    // Description Validation Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldAcceptDescriptionAtMinimumLength()
    {
        // Arrange & Act
        var role = new Role(ValidTitle, "ABC");

        // Assert
        Assert.AreEqual("ABC", role.Description);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptDescriptionAtMaximumLength()
    {
        // Arrange
        string description = new('A', 200);

        // Act
        var role = new Role(ValidTitle, description);

        // Assert
        Assert.AreEqual(200, role.Description.Length);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("A")]
    [DataRow("AB")]
    [DataRow(null)]
    public void Constructor_ShouldThrowDomainException_WhenDescriptionIsInvalid(
        string? description)
    {
        // Act & Assert
        Assert.Throws<DomainException>(
            () => new Role(ValidTitle, description!)
        );
    }

    [TestMethod]
    public void Constructor_ShouldThrowDomainException_WhenDescriptionExceedsMaximumLength()
    {
        // Arrange
        string description = new('A', 201);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => new Role(ValidTitle, description)
        );
    }

    // -----------------------------------------
    // UpdateTitle Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateTitle_ShouldUpdateTitle_WhenNewTitleIsValid()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act
        role.UpdateTitle("Product Manager");

        // Assert
        Assert.AreEqual("Product Manager", role.Title);
    }

    [TestMethod]
    public void UpdateTitle_ShouldTrimNewTitle()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act
        role.UpdateTitle("  Product Manager  ");

        // Assert
        Assert.AreEqual("Product Manager", role.Title);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("A")]
    [DataRow("AB")]
    [DataRow(null)]
    public void UpdateTitle_ShouldThrowDomainException_WhenNewTitleIsInvalid(
        string? title)
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => role.UpdateTitle(title!)
        );
    }

    [TestMethod]
    public void UpdateTitle_ShouldThrowDomainException_WhenTitleExceedsMaximumLength()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);
        string title = new('A', 51);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => role.UpdateTitle(title)
        );
    }

    [TestMethod]
    public void UpdateTitle_ShouldPreserveOldTitle_WhenNewTitleIsInvalid()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => role.UpdateTitle("AB")
        );

        Assert.AreEqual(ValidTitle, role.Title);
    }

    // -----------------------------------------
    // UpdateDescription Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateDescription_ShouldUpdateDescription_WhenNewDescriptionIsValid()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act
        role.UpdateDescription("Product management permissions");

        // Assert
        Assert.AreEqual(
            "Product management permissions",
            role.Description
        );
    }

    [TestMethod]
    public void UpdateDescription_ShouldTrimNewDescription()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act
        role.UpdateDescription("  Product management permissions  ");

        // Assert
        Assert.AreEqual(
            "Product management permissions",
            role.Description
        );
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("A")]
    [DataRow("AB")]
    [DataRow(null)]
    public void UpdateDescription_ShouldThrowDomainException_WhenNewDescriptionIsInvalid(
        string? description)
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => role.UpdateDescription(description!)
        );
    }

    [TestMethod]
    public void UpdateDescription_ShouldThrowDomainException_WhenDescriptionExceedsMaximumLength()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);
        string description = new('A', 201);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => role.UpdateDescription(description)
        );
    }

    [TestMethod]
    public void UpdateDescription_ShouldPreserveOldDescription_WhenNewDescriptionIsInvalid()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => role.UpdateDescription("AB")
        );

        Assert.AreEqual(ValidDescription, role.Description);
    }

    // -----------------------------------------
    // Status Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldSetInitialStatusToInactive()
    {
        // Arrange & Act
        var role = new Role(ValidTitle, ValidDescription);

        // Assert
        Assert.IsFalse(role.IsActive);
    }

    [TestMethod]
    public void Active_ShouldSetRoleStatusToActive()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act
        role.Activate();

        // Assert
        Assert.IsTrue(role.IsActive);
    }

    [TestMethod]
    public void Deactivate_ShouldSetRoleStatusToInactive()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);
        role.Activate();

        // Act
        role.Deactivate();

        // Assert
        Assert.IsFalse(role.IsActive);
    }

    [TestMethod]
    public void Active_ShouldRemainActive_WhenCalledMultipleTimes()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act
        role.Activate();
        role.Activate();

        // Assert
        Assert.IsTrue(role.IsActive);
    }

    [TestMethod]
    public void Deactivate_ShouldRemainInactive_WhenCalledMultipleTimes()
    {
        // Arrange
        var role = new Role(ValidTitle, ValidDescription);

        // Act
        role.Deactivate();
        role.Deactivate();

        // Assert
        Assert.IsFalse(role.IsActive);
    }

    // -----------------------------------------
    // AddPermission Tests
    // -----------------------------------------

    [TestMethod]
    public void AddPermission_ShouldAddPermission_WhenPermissionIsValid()
    {
        var role = new Role(ValidTitle, ValidDescription);
        const string permission = "user.view";

        role.AddPermission(permission);

        Assert.HasCount(1, role.Permissions);
        Assert.AreEqual(permission, role.Permissions.First());
    }

    [TestMethod]
    public void AddPermission_ShouldThrowArgumentException_WhenPermissionIsEmpty()
    {
        var role = new Role(ValidTitle, ValidDescription);

        Assert.Throws<ArgumentException>(
            () => role.AddPermission("")
        );

        Assert.IsEmpty(role.Permissions);
    }

    [TestMethod]
    public void AddPermission_ShouldThrowDomainException_WhenPermissionAlreadyExists()
    {
        var role = new Role(ValidTitle, ValidDescription);
        const string permission = "user.view";

        role.AddPermission(permission);

        Assert.Throws<DomainException>(
            () => role.AddPermission(permission)
        );

        Assert.HasCount(1, role.Permissions);
    }

    [TestMethod]
    public void AddPermission_ShouldAllowAddingDifferentPermissions()
    {
        var role = new Role(ValidTitle, ValidDescription);
        const string firstPermission = "user.view";
        const string secondPermission = "user.create";

        role.AddPermission(firstPermission);
        role.AddPermission(secondPermission);

        Assert.HasCount(2, role.Permissions);
        Assert.Contains(firstPermission, role.Permissions);
        Assert.Contains(secondPermission, role.Permissions);
    }

    // -----------------------------------------
    // RemovePermission Tests
    // -----------------------------------------

    [TestMethod]
    public void RemovePermission_ShouldRemovePermission_WhenPermissionExists()
    {
        var role = new Role(ValidTitle, ValidDescription);
        const string permission = "user.view";

        role.AddPermission(permission);
        role.RemovePermission(permission);

        Assert.IsEmpty(role.Permissions);
    }

    [TestMethod]
    public void RemovePermission_ShouldThrowArgumentException_WhenPermissionIsEmpty()
    {
        var role = new Role(ValidTitle, ValidDescription);

        Assert.Throws<ArgumentException>(
            () => role.RemovePermission("")
        );
    }

    [TestMethod]
    public void RemovePermission_ShouldThrowDomainException_WhenPermissionIsNotAssigned()
    {
        var role = new Role(ValidTitle, ValidDescription);

        Assert.Throws<DomainException>(
            () => role.RemovePermission("user.delete")
        );

        Assert.IsEmpty(role.Permissions);
    }

    [TestMethod]
    public void RemovePermission_ShouldPreserveOtherPermissions()
    {
        var role = new Role(ValidTitle, ValidDescription);
        const string firstPermission = "user.view";
        const string secondPermission = "user.create";

        role.AddPermission(firstPermission);
        role.AddPermission(secondPermission);
        role.RemovePermission(firstPermission);

        Assert.HasCount(1, role.Permissions);
        Assert.DoesNotContain(firstPermission, role.Permissions);
        Assert.Contains(secondPermission, role.Permissions);
    }
}
