using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Entities;

public class Employee
{
    [Key]
    public Guid Id { get; private set; }

    public string UserId { get; private set; } = null!;

    public Guid WarehouseId { get; private set; }
    [ForeignKey(nameof(WarehouseId))]
    public Warehouse Warehouse { get; private set; } = null!;

    public Guid WarehousePositionId { get; private set; }
    [ForeignKey(nameof(WarehousePositionId))]
    public Position Position { get; private set; } = null!;

    public DateTime AssignedAt { get; private set; }
    public string AssignedById { get; private set; } = null!;
    public DateTime? EndAt { get; private set; }

    public EmployeeStatus Status { get; private set; }


    public DateTime? UpdatedAt { get; private set; }
    public string? UpdatedBy { get; private set; } = null!;

    protected Employee() { }

    public Employee(
        string userId,
        Guid warehouseId,
        Guid warehouseRoleId,
        string assignedById,
        DateTime? endAt = null
        )
    {
        if (!EmployeeValidator.IsUserIdValid(userId))
            throw EmployeeErrors.InvalidUserId();
        if (!EmployeeValidator.IsWarehouseIdValid(warehouseId))
            throw EmployeeErrors.InvalidWarehouseId();
        if (!EmployeeValidator.IsWarehouseRoleIdValid(warehouseRoleId))
            throw EmployeeErrors.InvalidWarehouseRoleId();
        if (!EmployeeValidator.IsAssignedByValid(assignedById))
            throw EmployeeErrors.InvalidAssignedBy();

        var assignedAt = DateTime.UtcNow;
        if (!EmployeeValidator.IsEndAtValid(assignedAt, endAt))
            throw EmployeeErrors.InvalidEndAt();

        Id = Guid.CreateVersion7();
        UserId = userId.Trim();
        WarehouseId = warehouseId;
        WarehousePositionId = warehouseRoleId;
        AssignedById = assignedById.Trim();
        AssignedAt = assignedAt;
        EndAt = endAt;
        Status = EmployeeStatus.Active;
    }

    public void ChangePosition(Guid newWarehousePositionId, string updatedBy)
    {
        EnsureCanModify(updatedBy);
        EnsureNotEnded();

        if (!EmployeeValidator.IsWarehouseRoleIdValid(newWarehousePositionId))
            throw EmployeeErrors.InvalidWarehouseRoleId();

        WarehousePositionId = newWarehousePositionId;
        Touch(updatedBy);
    }

    public void EndAssignment(string endedById)
    {
        EnsureCanModify(endedById);
        EnsureNotEnded();
        var now = DateTime.UtcNow;

        if (EndAt is null || EndAt > now)
            EndAt = now;

        Status = EmployeeStatus.Ended;
        Touch(endedById);
    }

    public void Suspend(string endedById)
    {
        EnsureCanModify(endedById);
        EnsureNotEnded();

        if (Status != EmployeeStatus.Active)
            throw EmployeeErrors.InvalidStatusTransition();

        Status = EmployeeStatus.Suspended;
        Touch(endedById);
    }

    public void Reactivate(string endedById)
    {
        EnsureCanModify(endedById);
        EnsureNotEnded();

        if (EndAt <= DateTime.UtcNow)
            throw EmployeeErrors.AssignmentAlreadyEnded();

        if (Status != EmployeeStatus.Suspended)
            throw EmployeeErrors.InvalidStatusTransition();

        Status = EmployeeStatus.Active;
        Touch(endedById);
    }
    public void Extend(DateTime newEndAt, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotEnded();

        if (newEndAt <= DateTime.UtcNow || EndAt is null || newEndAt <= EndAt)
            throw EmployeeErrors.InvalidEndAt();

        EndAt = newEndAt;
        Touch(updatedById);
    }

    private void EnsureCanModify(string updatedById)
    {
        if (string.IsNullOrWhiteSpace(updatedById))
            throw CommonErrors.InvalidId("Updated By");
    }

    private void EnsureNotEnded()
    {
        if (Status == EmployeeStatus.Ended)
            throw EmployeeErrors.AssignmentAlreadyEnded();
    }

    private void Touch(string updatedById)
    {
        UpdatedBy = updatedById.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}