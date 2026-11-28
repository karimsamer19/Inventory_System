using Microsoft.VisualStudio.TestTools.UnitTesting;
using UserModule.Domain.Entities;

namespace Inventory.Tests.Modules.UserModule.Domain.Entities;

[TestClass]
public class TestPermissionEntity
{
    [TestMethod]
    [DataRow("Admin", "Admin Dashboard access permission")]
    public void TestPermissionEntityCreation_ValidParameters(string title, string description)
    {
        //Arrange
        Permission role = null!;
        //Act
        role = new Permission(title, description);
        //Assert
        Assert.IsNotNull(role);
    }
    [TestMethod]
    [DataRow(null, "Admin Dashboard access permission")]
    [DataRow("", "Admin Dashboard access permission")]
    [DataRow("   ", "Admin Dashboard access permission")]
    [DataRow("d", "Admin Dashboard access permission")]
    [DataRow("Product Manager", "d")]
    public void TestPermissionEntityCreation_InvalidParameters(string title, string description)
    {
        //Arrange
        Assert.Throws<ArgumentException>(() => new Permission(title, description));
    }
}
