using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;
using static WarehouseModuleTests.Data.WarehouseTestData;

namespace WarehouseModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class WarehouseEntityTests
{
    [TestMethod]
    public void Constructor_ShouldCreateWarehouse_WhenParametersAreValid()
    {
        var before = DateTime.UtcNow;
        var address = CreateAddress();
        var warehouse = CreateWarehouse(address: address);
        var after = DateTime.UtcNow;

        Assert.AreNotEqual(Guid.Empty, warehouse.Id);
        Assert.AreEqual(ValidName, warehouse.Name);
        Assert.AreEqual(ExpectedCode, warehouse.Code);
        Assert.AreEqual(address, warehouse.Address);
        Assert.AreEqual(ValidCreatorId, warehouse.CreatedById);
        Assert.AreEqual(WarehouseStatus.Draft, warehouse.Status);
        Assert.IsTrue(warehouse.IsDraft());
        Assert.IsTrue(warehouse.CreatedAt >= before && warehouse.CreatedAt <= after);
        Assert.AreEqual(DateTimeKind.Utc, warehouse.CreatedAt.Kind);
        Assert.IsNull(warehouse.UpdatedAt);
        Assert.IsNull(warehouse.UpdatedById);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_ShouldThrow_WhenNameIsBlank(string name)
    {
        Assert.Throws<DomainException>(() => CreateWarehouse(name: name));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenNameIsTooLong()
    {
        var name = new string('a', WarehouseValidator.NameMaxLength + 1);
        Assert.Throws<DomainException>(() => CreateWarehouse(name: name));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_ShouldThrow_WhenCodeIsBlank(string code)
    {
        Assert.Throws<DomainException>(() => CreateWarehouse(code: code));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenAddressIsNull()
    {
        Assert.Throws<DomainException>(() =>
            new WarehouseModule.Domain.Entities.Warehouse(ValidName, ValidCode, null!, ValidCreatorId));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenCreatorIdIsBlank()
    {
        Assert.Throws<DomainException>(() => CreateWarehouse(createdById: string.Empty));
    }

    [TestMethod]
    public void UpdateDetails_ShouldUpdateAndTrimName()
    {
        var warehouse = CreateWarehouse();

        warehouse.UpdateDetails("  Secondary Warehouse  ", ValidUpdaterId);

        Assert.AreEqual("Secondary Warehouse", warehouse.Name);
        Assert.AreEqual(ValidUpdaterId, warehouse.UpdatedById);
        Assert.IsNotNull(warehouse.UpdatedAt);
    }

    [TestMethod]
    public void UpdateDetails_ShouldThrow_WhenArchived()
    {
        var warehouse = CreateArchivedWarehouse();

        Assert.Throws<DomainException>(() => warehouse.UpdateDetails("New Name", ValidUpdaterId));
    }

    [TestMethod]
    public void ChangeAddress_ShouldUpdateAddress()
    {
        var warehouse = CreateWarehouse();
        var newAddress = CreateAddress(street: "456 Nile St", city: "Giza", state: "Giza", postalCode: "12511");

        warehouse.ChangeAddress(newAddress, ValidUpdaterId);

        Assert.AreEqual(newAddress, warehouse.Address);
        Assert.AreEqual(ValidUpdaterId, warehouse.UpdatedById);
    }

    [TestMethod]
    public void Activate_ShouldActivateDraftWarehouse()
    {
        var warehouse = CreateActiveWarehouse();

        Assert.IsTrue(warehouse.IsActive());
        Assert.AreEqual(WarehouseStatus.Active, warehouse.Status);
    }

    [TestMethod]
    public void Activate_ShouldThrow_WhenAlreadyActiveOrArchived()
    {
        var active = CreateActiveWarehouse();
        Assert.Throws<DomainException>(() => active.Activate(ValidUpdaterId));

        var archived = CreateArchivedWarehouse();
        Assert.Throws<DomainException>(() => archived.Activate(ValidUpdaterId));
    }

    [TestMethod]
    public void Deactivate_ShouldDeactivateActiveWarehouse()
    {
        var warehouse = CreateActiveWarehouse();

        warehouse.Deactivate(ValidUpdaterId);

        Assert.IsTrue(warehouse.IsInactive());
    }

    [TestMethod]
    public void Deactivate_ShouldThrow_WhenNotActive()
    {
        var warehouse = CreateWarehouse();

        Assert.Throws<DomainException>(() => warehouse.Deactivate(ValidUpdaterId));
    }

    [TestMethod]
    public void Archive_ShouldArchiveDraftWarehouse()
    {
        var warehouse = CreateArchivedWarehouse();

        Assert.IsTrue(warehouse.IsArchived());
    }

    [TestMethod]
    public void Archive_ShouldThrow_WhenActiveOrAlreadyArchived()
    {
        var active = CreateActiveWarehouse();
        Assert.Throws<DomainException>(() => active.Archive(ValidUpdaterId));

        var archived = CreateArchivedWarehouse();
        Assert.Throws<DomainException>(() => archived.Archive(ValidUpdaterId));
    }

    [TestMethod]
    public void Restore_ShouldReturnArchivedWarehouseToDraft()
    {
        var warehouse = CreateArchivedWarehouse();

        warehouse.Restore(ValidUpdaterId);

        Assert.IsTrue(warehouse.IsDraft());
    }

    [TestMethod]
    public void Restore_ShouldThrow_WhenNotArchived()
    {
        var warehouse = CreateWarehouse();

        Assert.Throws<DomainException>(() => warehouse.Restore(ValidUpdaterId));
    }
}
