using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using static WarehouseModuleTests.Data.LocationTypeTestData;

namespace WarehouseModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class LocationTypeEntityTests
{
    [TestMethod]
    public void Constructor_ShouldCreateLocationType_WhenParametersAreValid()
    {
        var type = CreateLocationType();

        Assert.AreNotEqual(Guid.Empty, type.Id);
        Assert.AreEqual(ValidName, type.Name);
        Assert.IsTrue(type.CanStoreStock);
        Assert.AreEqual(LocationTypeStatus.Draft, type.Status);
        Assert.IsTrue(type.IsDraft());
        Assert.IsEmpty(type.AllowedChildren);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_ShouldThrow_WhenNameIsBlank(string name)
    {
        Assert.Throws<DomainException>(() => CreateLocationType(name: name));
    }

    [TestMethod]
    public void UpdateDetails_ShouldUpdateNameAndCanStoreStock()
    {
        var type = CreateLocationType();

        type.UpdateDetails("  Shelf  ", ValidUpdaterId);

        Assert.AreEqual("Shelf", type.Name);
        Assert.AreEqual(ValidUpdaterId, type.UpdatedById);
    }
    [TestMethod]
    public void DisableStoreStock_ShowBeTrue()
    {
        var type = CreateLocationType();

        type.DisableStockStorage( ValidUpdaterId);

        Assert.IsFalse(type.CanStoreStock);
    }
    [TestMethod]
    public void EnableStoreStock_ShowBeTrue()
    {
        var type = CreateLocationType();

        type.EnableStockStorage( ValidUpdaterId);

        Assert.IsTrue(type.CanStoreStock);
    }

    [TestMethod]
    public void AddAllowedChild_ShouldAddRule()
    {
        var type = CreateLocationType();
        var childTypeId = Guid.NewGuid();

        type.AddAllowedChild(childTypeId, ValidUpdaterId);

        Assert.HasCount(1, type.AllowedChildren);
        Assert.IsTrue(type.AllowedChildren.Any(r => r.ParentTypeId == type.Id && r.ChildTypeId == childTypeId));
    }

    [TestMethod]
    public void AddAllowedChild_ShouldThrow_WhenDuplicateOrSelf()
    {
        var type = CreateLocationType();
        var childTypeId = Guid.NewGuid();

        Assert.Throws<DomainException>(() => type.AddAllowedChild(type.Id, ValidUpdaterId));

        type.AddAllowedChild(childTypeId, ValidUpdaterId);
        Assert.Throws<DomainException>(() => type.AddAllowedChild(childTypeId, ValidUpdaterId));
    }

    [TestMethod]
    public void RemoveAllowedChild_ShouldRemoveRule()
    {
        var type = CreateLocationType();
        var childTypeId = Guid.NewGuid();
        type.AddAllowedChild(childTypeId, ValidUpdaterId);

        type.RemoveAllowedChild(childTypeId, ValidUpdaterId);

        Assert.IsEmpty(type.AllowedChildren);
    }

    [TestMethod]
    public void RemoveAllowedChild_ShouldThrow_WhenNotFound()
    {
        var type = CreateLocationType();

        Assert.Throws<DomainException>(() => type.RemoveAllowedChild(Guid.NewGuid(), ValidUpdaterId));
    }

    [TestMethod]
    public void Lifecycle_ActivateDeactivateArchiveRestore_ShouldWork()
    {
        var type = CreateLocationType();

        type.Activate(ValidUpdaterId);
        Assert.IsTrue(type.IsActive());

        type.Deactivate(ValidUpdaterId);
        Assert.IsTrue(type.IsInactive());

        type.Archive(ValidUpdaterId);
        Assert.IsTrue(type.IsArchived());

        type.Restore(ValidUpdaterId);
        Assert.IsTrue(type.IsDraft());
    }
}