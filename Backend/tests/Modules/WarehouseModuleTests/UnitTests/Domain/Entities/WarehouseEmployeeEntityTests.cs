using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using static WarehouseModuleTests.Data.WarehouseEmployeeTestData;

namespace WarehouseModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class WarehouseEmployeeEntityTests
{
    [TestMethod]
    public void Constructor_ShouldCreateEmployee_WhenParametersAreValid()
    {
        var endAt = DateTime.UtcNow.AddDays(30);
        var employee = CreateEmployee(endAt: endAt);

        Assert.AreNotEqual(Guid.Empty, employee.Id);
        Assert.AreEqual(ValidUserId, employee.UserId);
        Assert.AreEqual(ValidWarehouseId, employee.WarehouseId);
        Assert.AreEqual(ValidPositionId, employee.WarehousePositionId);
        Assert.AreEqual(ValidAssignedById, employee.AssignedById);
        Assert.AreEqual(endAt, employee.EndAt);
        Assert.AreEqual(WarehouseEmployeeStatus.Active, employee.Status);
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenIdsAreInvalid()
    {
        Assert.Throws<DomainException>(() => CreateEmployee(userId: string.Empty));
        Assert.Throws<DomainException>(() => CreateEmployee(warehouseId: Guid.Empty));
        Assert.Throws<DomainException>(() => CreateEmployee(positionId: Guid.Empty));
        Assert.Throws<DomainException>(() => CreateEmployee(assignedById: string.Empty));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenEndAtIsInPast()
    {
        Assert.Throws<DomainException>(() => CreateEmployee(endAt: DateTime.UtcNow.AddDays(-1)));
    }

    [TestMethod]
    public void ChangePosition_ShouldUpdatePosition()
    {
        var employee = CreateEmployee();
        var newPositionId = Guid.NewGuid();

        employee.ChangePosition(newPositionId, ValidUpdaterId);

        Assert.AreEqual(newPositionId, employee.WarehousePositionId);
        Assert.AreEqual(ValidUpdaterId, employee.UpdatedBy);
        Assert.IsNotNull(employee.UpdatedAt);
    }

    [TestMethod]
    public void Suspend_And_Reactivate_ShouldWork()
    {
        var employee = CreateEmployee(endAt: DateTime.UtcNow.AddDays(10));

        employee.Suspend(ValidUpdaterId);
        Assert.AreEqual(WarehouseEmployeeStatus.Suspended, employee.Status);

        employee.Reactivate(ValidUpdaterId);
        Assert.AreEqual(WarehouseEmployeeStatus.Active, employee.Status);
    }

    [TestMethod]
    public void Extend_ShouldExtendEndAt()
    {
        var initialEnd = DateTime.UtcNow.AddDays(10);
        var extendedEnd = DateTime.UtcNow.AddDays(30);
        var employee = CreateEmployee(endAt: initialEnd);

        employee.Extend(extendedEnd, ValidUpdaterId);

        Assert.AreEqual(extendedEnd, employee.EndAt);
    }

    [TestMethod]
    public void Extend_ShouldThrow_WhenNewEndAtIsNotLater()
    {
        var initialEnd = DateTime.UtcNow.AddDays(10);
        var employee = CreateEmployee(endAt: initialEnd);

        Assert.Throws<DomainException>(() => employee.Extend(initialEnd.AddDays(-1), ValidUpdaterId));
    }

    [TestMethod]
    public void EndAssignment_ShouldEndAndRejectFurtherChanges()
    {
        var employee = CreateEmployee(endAt: DateTime.UtcNow.AddDays(10));

        employee.EndAssignment(ValidUpdaterId);

        Assert.AreEqual(WarehouseEmployeeStatus.Ended, employee.Status);
        Assert.Throws<DomainException>(() => employee.ChangePosition(Guid.NewGuid(), ValidUpdaterId));
        Assert.Throws<DomainException>(() => employee.Suspend(ValidUpdaterId));
    }
}
