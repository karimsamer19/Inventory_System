using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using static WarehouseModuleTests.Data.WarehousePositionTestData;

namespace WarehouseModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class WarehousePositionEntityTests
{
    [TestMethod]
    public void Constructor_ShouldCreatePosition_WhenParametersAreValid()
    {
        var position = CreatePosition();

        Assert.AreNotEqual(Guid.Empty, position.Id);
        Assert.AreEqual(ValidName, position.Name);
        Assert.AreEqual(ValidCreatorId, position.CreatedById);
        Assert.AreEqual(WarehousePositionStatus.Active, position.Status);
        Assert.IsTrue(position.IsActive());
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_ShouldThrow_WhenNameIsBlank(string name)
    {
        Assert.Throws<DomainException>(() => CreatePosition(name: name));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenCreatorIdIsBlank()
    {
        Assert.Throws<DomainException>(() => CreatePosition(createdById: string.Empty));
    }

    [TestMethod]
    public void UpdateName_ShouldUpdateAndTrimName()
    {
        var position = CreatePosition();

        position.UpdateName("  Supervisor  ", ValidUpdaterId);

        Assert.AreEqual("Supervisor", position.Name);
        Assert.AreEqual(ValidUpdaterId, position.UpdatedById);
        Assert.IsNotNull(position.UpdatedAt);
    }

    [TestMethod]
    public void Deactivate_And_Activate_ShouldWork()
    {
        var position = CreatePosition();

        position.Deactivate(ValidUpdaterId);
        Assert.AreEqual(WarehousePositionStatus.Inactive, position.Status);
        Assert.IsFalse(position.IsActive());

        position.Activate(ValidUpdaterId);
        Assert.AreEqual(WarehousePositionStatus.Active, position.Status);
        Assert.IsTrue(position.IsActive());
    }

    [TestMethod]
    public void Activate_ShouldThrow_WhenAlreadyActive()
    {
        var position = CreatePosition();

        Assert.Throws<DomainException>(() => position.Activate(ValidUpdaterId));
    }

    [TestMethod]
    public void Deactivate_ShouldThrow_WhenAlreadyInactive()
    {
        var position = CreatePosition();
        position.Deactivate(ValidUpdaterId);

        Assert.Throws<DomainException>(() => position.Deactivate(ValidUpdaterId));
    }
}
