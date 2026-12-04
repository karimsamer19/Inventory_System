
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UserModule.Domain.Entities;
using UserModule.Domain.Errors;

namespace Tests.Modules.UserModule.UnitTests.Domain.Entities;

[TestClass]
public class TestPermissionEntity
{
    private const string ValidTitle = "Admin";
    private const string ValidDescription = "Admin Dashboard access permission";

    // -----------------------------------------
    // Constructor Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldCreatePermission_WhenParametersAreValid()
    {
        // Arrange & Act
        var permission = new Permission(ValidTitle, ValidDescription);

        // Assert
        Assert.AreNotEqual(Guid.Empty, permission.Id);
        Assert.AreEqual(ValidTitle, permission.Title);
        Assert.AreEqual(ValidDescription, permission.Description);
        Assert.IsFalse(permission.IsAssigned());
        Assert.IsNotNull(permission.RolesPermission);
        Assert.IsEmpty(permission.RolesPermission);
    }

    [TestMethod]
    public void Constructor_ShouldTrimTitleAndDescription()
    {
        // Arrange & Act
        var permission = new Permission(
            "  Admin  ",
            "  Admin Dashboard access permission  "
        );

        // Assert
        Assert.AreEqual(ValidTitle, permission.Title);
        Assert.AreEqual(ValidDescription, permission.Description);
    }

    // -----------------------------------------
    // Title Validation Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldAcceptTitleAtMinimumLength()
    {
        // Arrange & Act
        var permission = new Permission("ABC", ValidDescription);

        // Assert
        Assert.AreEqual("ABC", permission.Title);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptTitleAtMaximumLength()
    {
        // Arrange
        string title = new('A', 50);

        // Act
        var permission = new Permission(title, ValidDescription);

        // Assert
        Assert.AreEqual(50, permission.Title.Length);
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
        // Arrange & Act & Assert
        Assert.Throws<DomainException>(
            () => new Permission(title!, ValidDescription)
        );
    }

    [TestMethod]
    public void Constructor_ShouldThrowDomainException_WhenTitleExceedsMaximumLength()
    {
        // Arrange
        string title = new('A', 51);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => new Permission(title, ValidDescription)
        );
    }

    // -----------------------------------------
    // Description Validation Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldAcceptDescriptionAtMinimumLength()
    {
        // Arrange & Act
        var permission = new Permission(ValidTitle, "ABC");

        // Assert
        Assert.AreEqual("ABC", permission.Description);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptDescriptionAtMaximumLength()
    {
        // Arrange
        string description = new('A', 200);

        // Act
        var permission = new Permission(ValidTitle, description);

        // Assert
        Assert.AreEqual(200, permission.Description.Length);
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
        // Arrange & Act & Assert
        Assert.Throws<DomainException>(
            () => new Permission(ValidTitle, description!)
        );
    }

    [TestMethod]
    public void Constructor_ShouldThrowDomainException_WhenDescriptionExceedsMaximumLength()
    {
        // Arrange
        string description = new('A', 201);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => new Permission(ValidTitle, description)
        );
    }

    // -----------------------------------------
    // UpdateTitle Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateTitle_ShouldUpdateTitle_WhenNewTitleIsValid()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);

        // Act
        permission.UpdateTitle("Product Manager");

        // Assert
        Assert.AreEqual("Product Manager", permission.Title);
    }

    [TestMethod]
    public void UpdateTitle_ShouldTrimNewTitle()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);

        // Act
        permission.UpdateTitle("  Product Manager  ");

        // Assert
        Assert.AreEqual("Product Manager", permission.Title);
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
        var permission = new Permission(ValidTitle, ValidDescription);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => permission.UpdateTitle(title!)
        );
    }

    [TestMethod]
    public void UpdateTitle_ShouldThrowDomainException_WhenTitleExceedsMaximumLength()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);
        string title = new('A', 51);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => permission.UpdateTitle(title)
        );
    }

    [TestMethod]
    public void UpdateTitle_ShouldPreserveOldTitle_WhenNewTitleIsInvalid()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);

        // Act
        Assert.Throws<DomainException>(
            () => permission.UpdateTitle("AB")
        );

        // Assert
        Assert.AreEqual(ValidTitle, permission.Title);
    }

    // -----------------------------------------
    // UpdateDescription Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateDescription_ShouldUpdateDescription_WhenNewDescriptionIsValid()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);

        // Act
        permission.UpdateDescription("Manage products");

        // Assert
        Assert.AreEqual("Manage products", permission.Description);
    }

    [TestMethod]
    public void UpdateDescription_ShouldTrimNewDescription()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);

        // Act
        permission.UpdateDescription("  Manage products  ");

        // Assert
        Assert.AreEqual("Manage products", permission.Description);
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
        var permission = new Permission(ValidTitle, ValidDescription);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => permission.UpdateDescription(description!)
        );
    }

    [TestMethod]
    public void UpdateDescription_ShouldThrowDomainException_WhenDescriptionExceedsMaximumLength()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);
        string description = new('A', 201);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => permission.UpdateDescription(description)
        );
    }

    [TestMethod]
    public void UpdateDescription_ShouldPreserveOldDescription_WhenNewDescriptionIsInvalid()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);

        // Act
        Assert.Throws<DomainException>(
            () => permission.UpdateDescription("AB")
        );

        // Assert
        Assert.AreEqual(ValidDescription, permission.Description);
    }

    // -----------------------------------------
    // IsAssigned Tests
    // -----------------------------------------

    [TestMethod]
    public void IsAssigned_ShouldReturnFalse_WhenPermissionHasNoRoleAssignments()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);

        // Act
        bool result = permission.IsAssigned();

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsAssigned_ShouldReturnTrue_WhenPermissionHasRoleAssignment()
    {
        // Arrange
        var permission = new Permission(ValidTitle, ValidDescription);
        var rolePermission = new RolePermission(
            Guid.NewGuid(),
            permission.Id
        );

        // Act
        permission.RolesPermission.Add(rolePermission);

        // Assert
        Assert.IsTrue(permission.IsAssigned());
    }
}
