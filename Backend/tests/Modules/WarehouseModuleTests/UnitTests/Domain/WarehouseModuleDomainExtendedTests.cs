using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.ValueObjects;
using WarehouseModuleTests.Data;

namespace WarehouseModuleTests.UnitTests.Domain;

[TestClass]
public class WarehouseModuleDomainExtendedTests
{
    // =========================================================================
    // Address Value Object Boundaries
    // =========================================================================

    [TestMethod]
    public void Address_Constructor_AtExactMinAndMaxBoundaries_ShouldSucceed()
    {
        var minAddr = new Address("AB", "CD", "EF", "GH", "12");
        Assert.AreEqual("AB", minAddr.Street);
        Assert.AreEqual("12", minAddr.PostalCode);

        var maxAddr = new Address(
            new string('S', 200),
            new string('C', 100),
            new string('T', 100),
            new string('N', 100),
            new string('P', 20));
        Assert.AreEqual(200, maxAddr.Street.Length);
        Assert.AreEqual(20, maxAddr.PostalCode.Length);
    }

    [TestMethod]
    public void Address_Constructor_OutsideLengthBoundaries_ShouldThrowDomainException()
    {
        Assert.ThrowsExactly<DomainException>(() => new Address("A", "Cairo", "Cairo", "Egypt", "11511"));
        Assert.ThrowsExactly<DomainException>(() => new Address(new string('S', 201), "Cairo", "Cairo", "Egypt", "11511"));
        Assert.ThrowsExactly<DomainException>(() => new Address("Street 1", "C", "Cairo", "Egypt", "11511"));
        Assert.ThrowsExactly<DomainException>(() => new Address("Street 1", new string('C', 101), "Cairo", "Egypt", "11511"));
        Assert.ThrowsExactly<DomainException>(() => new Address("Street 1", "Cairo", "S", "Egypt", "11511"));
        Assert.ThrowsExactly<DomainException>(() => new Address("Street 1", "Cairo", new string('T', 101), "Egypt", "11511"));
        Assert.ThrowsExactly<DomainException>(() => new Address("Street 1", "Cairo", "Cairo", "E", "11511"));
        Assert.ThrowsExactly<DomainException>(() => new Address("Street 1", "Cairo", "Cairo", new string('N', 101), "11511"));
        Assert.ThrowsExactly<DomainException>(() => new Address("Street 1", "Cairo", "Cairo", "Egypt", "1"));
        Assert.ThrowsExactly<DomainException>(() => new Address("Street 1", "Cairo", "Cairo", "Egypt", new string('P', 21)));
    }

    // =========================================================================
    // Warehouse Extended Domain Tests
    // =========================================================================

    [TestMethod]
    public void Warehouse_BoundaryLengthsAndAddressInvariants_ShouldBeEnforced()
    {
        Assert.ThrowsExactly<DomainException>(() => WarehouseTestData.CreateWarehouse(name: "AB"));
        Assert.ThrowsExactly<DomainException>(() => WarehouseTestData.CreateWarehouse(code: "A"));
        Assert.ThrowsExactly<DomainException>(() => WarehouseTestData.CreateWarehouse(code: new string('C', 31)));

        var wh = WarehouseTestData.CreateWarehouse();
        Assert.ThrowsExactly<DomainException>(() => wh.ChangeAddress(null!, WarehouseTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => wh.ChangeAddress(WarehouseTestData.CreateAddress(), " "));
        Assert.ThrowsExactly<DomainException>(() => wh.UpdateDetails("Valid Name", ""));

        var archived = WarehouseTestData.CreateArchivedWarehouse();
        var ex = Assert.ThrowsExactly<DomainException>(() => archived.ChangeAddress(WarehouseTestData.CreateAddress(), WarehouseTestData.ValidUpdaterId));
        Assert.AreEqual(WarehouseErrors.WarehouseArchived().Message, ex.Message);

        // Inactive -> Activate and Inactive -> Archive
        var active = WarehouseTestData.CreateActiveWarehouse();
        active.Deactivate(WarehouseTestData.ValidUpdaterId);
        Assert.IsTrue(active.IsInactive());
        active.Activate(WarehouseTestData.ValidUpdaterId);
        Assert.IsTrue(active.IsActive());
        active.Deactivate(WarehouseTestData.ValidUpdaterId);
        active.Archive(WarehouseTestData.ValidUpdaterId);
        Assert.IsTrue(active.IsArchived());
    }

    // =========================================================================
    // Location Extended Domain Tests
    // =========================================================================

    [TestMethod]
    public void Location_ValidationAndParentInvariants_ShouldBeEnforced()
    {
        Assert.ThrowsExactly<DomainException>(() => WarehouseLocationTestData.CreateLocation(name: "A"));
        Assert.ThrowsExactly<DomainException>(() => WarehouseLocationTestData.CreateLocation(name: new string('N', 101)));
        Assert.ThrowsExactly<DomainException>(() => WarehouseLocationTestData.CreateLocation(code: "A"));
        Assert.ThrowsExactly<DomainException>(() => WarehouseLocationTestData.CreateLocation(code: new string('C', 51)));
        Assert.ThrowsExactly<DomainException>(() => WarehouseLocationTestData.CreateLocation(locationPurpose: (LocationPurpose)999));
        Assert.ThrowsExactly<DomainException>(() => WarehouseLocationTestData.CreateLocation(createdById: "   "));

        var location = WarehouseLocationTestData.CreateLocation(parentLocationId: WarehouseLocationTestData.ValidParentLocationId);
        // Detach to root (null parent)
        location.ChangeParent(null, WarehouseLocationTestData.ValidUpdaterId);
        Assert.IsNull(location.ParentLocationId);

        // Guid.Empty parent rejected
        Assert.ThrowsExactly<DomainException>(() => location.ChangeParent(Guid.Empty, WarehouseLocationTestData.ValidUpdaterId));
        // Empty updater rejected
        Assert.ThrowsExactly<DomainException>(() => location.ChangeParent(Guid.NewGuid(), ""));
        Assert.ThrowsExactly<DomainException>(() => location.ChangeLocationType(Guid.Empty, WarehouseLocationTestData.ValidUpdaterId));
    }

    [TestMethod]
    public void Location_InvalidStateTransitions_ShouldThrowDomainException()
    {
        var active = WarehouseLocationTestData.CreateActiveLocation();
        Assert.ThrowsExactly<DomainException>(() => active.Activate(WarehouseLocationTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => active.Archive(WarehouseLocationTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => active.Restore(WarehouseLocationTestData.ValidUpdaterId));

        var draft = WarehouseLocationTestData.CreateLocation();
        Assert.ThrowsExactly<DomainException>(() => draft.Deactivate(WarehouseLocationTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => draft.Restore(WarehouseLocationTestData.ValidUpdaterId));

        var archived = WarehouseLocationTestData.CreateArchivedLocation();
        Assert.ThrowsExactly<DomainException>(() => archived.Activate(WarehouseLocationTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.Deactivate(WarehouseLocationTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.Archive(WarehouseLocationTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.UpdateDetails("New", LocationPurpose.Storage, WarehouseLocationTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.ChangeParent(null, WarehouseLocationTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.ChangeLocationType(Guid.NewGuid(), WarehouseLocationTestData.ValidUpdaterId));
    }

    // =========================================================================
    // LocationType & LocationTypeRule Extended Domain Tests
    // =========================================================================

    [TestMethod]
    public void LocationType_BoundariesRulesAndArchivedRestrictions_ShouldBeEnforced()
    {
        Assert.ThrowsExactly<DomainException>(() => LocationTypeTestData.CreateLocationType(name: "A"));
        Assert.ThrowsExactly<DomainException>(() => LocationTypeTestData.CreateLocationType(name: new string('L', 101)));
        Assert.ThrowsExactly<DomainException>(() => LocationTypeTestData.CreateLocationType(createdById: " "));

        var lt = LocationTypeTestData.CreateLocationType();
        // LocationTypeRule validates childTypeId != Guid.Empty
        Assert.ThrowsExactly<DomainException>(() => lt.AddAllowedChild(Guid.Empty, LocationTypeTestData.ValidUpdaterId));

        var archived = LocationTypeTestData.CreateArchivedLocationType();
        Assert.ThrowsExactly<DomainException>(() => archived.UpdateDetails("Valid", LocationTypeTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.AddAllowedChild(Guid.NewGuid(), LocationTypeTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.RemoveAllowedChild(Guid.NewGuid(), LocationTypeTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.EnableStockStorage(LocationTypeTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.DisableStockStorage(LocationTypeTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.Archive(LocationTypeTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => archived.Activate(LocationTypeTestData.ValidUpdaterId));

        archived.Restore(LocationTypeTestData.ValidUpdaterId);
        Assert.AreEqual(LocationTypeStatus.Draft, archived.Status);
    }

    // =========================================================================
    // Employee Extended Domain Tests
    // =========================================================================

    [TestMethod]
    public void Employee_NullEndAt_SuspendReactivateExtendAndEndInvariants_ShouldBeEnforced()
    {
        // Indefinite assignment (EndAt == null)
        var employee = WarehouseEmployeeTestData.CreateEmployee(endAt: null);
        Assert.IsNull(employee.EndAt);
        Assert.AreEqual(EmployeeStatus.Active, employee.Status);

        // Extend fails when EndAt is null
        Assert.ThrowsExactly<DomainException>(() => employee.Extend(DateTime.UtcNow.AddDays(30), WarehouseEmployeeTestData.ValidUpdaterId));

        // Suspend -> Reactivate with null EndAt succeeds
        employee.Suspend(WarehouseEmployeeTestData.ValidUpdaterId);
        Assert.AreEqual(EmployeeStatus.Suspended, employee.Status);
        // Suspending already suspended throws
        Assert.ThrowsExactly<DomainException>(() => employee.Suspend(WarehouseEmployeeTestData.ValidUpdaterId));

        employee.Reactivate(WarehouseEmployeeTestData.ValidUpdaterId);
        Assert.AreEqual(EmployeeStatus.Active, employee.Status);
        // Reactivating already active throws
        Assert.ThrowsExactly<DomainException>(() => employee.Reactivate(WarehouseEmployeeTestData.ValidUpdaterId));

        // Invalid position ID & blank updater
        Assert.ThrowsExactly<DomainException>(() => employee.ChangePosition(Guid.Empty, WarehouseEmployeeTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => employee.ChangePosition(Guid.NewGuid(), " "));

        // EndAssignment sets EndAt when null and cannot be ended twice
        employee.EndAssignment(WarehouseEmployeeTestData.ValidUpdaterId);
        Assert.AreEqual(EmployeeStatus.Ended, employee.Status);
        Assert.IsNotNull(employee.EndAt);
        Assert.ThrowsExactly<DomainException>(() => employee.EndAssignment(WarehouseEmployeeTestData.ValidUpdaterId));
    }

    // =========================================================================
    // Position Extended Domain Tests
    // =========================================================================

    [TestMethod]
    public void Position_BoundariesAndInvalidUpdate_ShouldBeEnforced()
    {
        Assert.ThrowsExactly<DomainException>(() => WarehousePositionTestData.CreatePosition(name: "A"));
        Assert.ThrowsExactly<DomainException>(() => WarehousePositionTestData.CreatePosition(name: new string('P', 101)));

        var pos = WarehousePositionTestData.CreatePosition();
        Assert.ThrowsExactly<DomainException>(() => pos.UpdateName("A", WarehousePositionTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => pos.UpdateName("Supervisor", " "));
    }
}
