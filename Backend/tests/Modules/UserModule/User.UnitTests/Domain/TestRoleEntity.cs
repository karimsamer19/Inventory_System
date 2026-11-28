using UserModule.Domain.Entities;

namespace Inventory.Tests.Modules.UserModule.Domain.Entities;

[TestClass]
public class TestRoleEntity
{
    [TestMethod]
    [DataRow("Admin", "Administrator role with full permissions")]
    public void TestRoleEntityCreation_ValidParameters(string title, string description)
    {
        //Arrange
        Role role = null!;
        //Act
        role = new Role(title, description);
        //Assert
        Assert.IsNotNull(role);
    }
    [TestMethod]
    [DataRow(null, "Administrator role with full permissions")]
    [DataRow("", "Administrator role with full permissions")]
    [DataRow("   ", "Administrator role with full permissions")]
    [DataRow("d", "Administrator role with full permissions")]
    [DataRow("admin", "d")]
    public void TestRoleEntityCreation_InvalidParameters(string title, string description)
    {
        //Arrange
        Assert.Throws<ArgumentException>(() => new Role(title, description));
    }

}
