using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using static WarehouseModuleTests.Data.WarehouseLocationTestData;

namespace WarehouseModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class WarehouseLocationEntityTests
{
    [TestMethod]
    public void Constructor_ShouldCreateLocation_WhenParametersAreValid()
    {
        var location = CreateLocation(parentLocationId: ValidParentLocationId);

        Assert.AreNotEqual(Guid.Empty, location.Id);
        Assert.AreEqual(ValidName, location.Name);
        Assert.AreEqual(ExpectedCode, location.Code);
        Assert.AreEqual(ValidWarehouseId, location.WarehouseId);
        Assert.AreEqual(ValidLocationTypeId, location.LocationTypeId);
        Assert.AreEqual(ValidParentLocationId, location.ParentLocationId);
        Assert.AreEqual(LocationPurpose.Storage, location.LocationPurpose);
        Assert.AreEqual(WarehouseLocationStatus.Draft, location.Status);
        Assert.IsTrue(location.IsDraft());
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenWarehouseIdIsEmpty()
    {
        Assert.Throws<DomainException>(() => CreateLocation(warehouseId: Guid.Empty));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenLocationTypeIdIsEmpty()
    {
        Assert.Throws<DomainException>(() => CreateLocation(locationTypeId: Guid.Empty));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenParentLocationIdIsEmpty()
    {
        Assert.Throws<DomainException>(() => CreateLocation(parentLocationId: Guid.Empty));
    }

    [TestMethod]
    public void UpdateDetails_ShouldUpdateNameAndPurpose()
    {
        var location = CreateLocation();

        location.UpdateDetails("  Zone B  ", LocationPurpose.Picking, ValidUpdaterId);

        Assert.AreEqual("Zone B", location.Name);
        Assert.AreEqual(LocationPurpose.Picking, location.LocationPurpose);
        Assert.AreEqual(ValidUpdaterId, location.UpdatedById);
        Assert.IsNotNull(location.UpdatedAt);
    }

    [TestMethod]
    public void ChangeParent_ShouldThrow_WhenSelfParent()
    {
        var location = CreateLocation();

        Assert.Throws<DomainException>(() => location.ChangeParent(location.Id, ValidUpdaterId));
    }

    [TestMethod]
    public void ChangeParent_ShouldUpdateParent()
    {
        var location = CreateLocation();
        var newParentId = Guid.NewGuid();

        location.ChangeParent(newParentId, ValidUpdaterId);

        Assert.AreEqual(newParentId, location.ParentLocationId);
    }

    [TestMethod]
    public void ChangeLocationType_ShouldUpdateType()
    {
        var location = CreateLocation();
        var newTypeId = Guid.NewGuid();

        location.ChangeLocationType(newTypeId, ValidUpdaterId);

        Assert.AreEqual(newTypeId, location.LocationTypeId);
    }

    [TestMethod]
    public void Activate_Deactivate_Archive_Restore_LifecycleShouldWork()
    {
        var location = CreateLocation();

        location.Activate(ValidUpdaterId);
        Assert.IsTrue(location.IsActive());

        location.Deactivate(ValidUpdaterId);
        Assert.IsTrue(location.IsInactive());

        location.Archive(ValidUpdaterId);
        Assert.IsTrue(location.IsArchived());

        location.Restore(ValidUpdaterId);
        Assert.IsTrue(location.IsDraft());
    }

    [TestMethod]
    public void ArchivedLocation_ShouldRejectModifications()
    {
        var location = CreateArchivedLocation();

        Assert.Throws<DomainException>(() =>
            location.UpdateDetails("Zone C", LocationPurpose.Shipping, ValidUpdaterId));
        Assert.Throws<DomainException>(() =>
            location.ChangeParent(Guid.NewGuid(), ValidUpdaterId));
        Assert.Throws<DomainException>(() =>
            location.ChangeLocationType(Guid.NewGuid(), ValidUpdaterId));
    }
}
