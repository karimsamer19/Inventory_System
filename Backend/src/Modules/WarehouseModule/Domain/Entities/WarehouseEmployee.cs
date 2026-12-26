using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Entities;

public class WarehouseEmployee
{
    [Key]
    public Guid Id { get; private set; }

    public string UserId { get; private set; } = null!;

    public Guid WarehouseId { get; private set; }
    [ForeignKey(nameof(WarehouseId))]
    public Warehouse Warehouse { get; private set; } = null!;

    public Guid WarehousePositionId { get; private set; }
    [ForeignKey(nameof(WarehousePositionId))]
    public WarehousePosition WarehousePosition { get; private set; } = null!;

    public DateTime AssignedAt { get; private set; }
    public string AssignedById { get; private set; } = null!;
    public DateTime? EndAt { get; private set; }

    public WarehouseEmployeeStatus Status { get; private set; }


    public DateTime? UpdatedAt { get; private set; }
    public string? UpdatedBy { get; private set; } = null!;

    protected WarehouseEmployee() { }

    public WarehouseEmployee(
        string userId,
        Guid warehouseId,
        Guid warehouseRoleId,
        string assignedById,
        DateTime? endAt = null
        )
    {
        if (!WarehouseEmployeeValidator.IsUserIdValid(userId))
            throw WarehouseEmployeeErrors.InvalidUserId();
        if (!WarehouseEmployeeValidator.IsWarehouseIdValid(warehouseId))
            throw WarehouseEmployeeErrors.InvalidWarehouseId();
        if (!WarehouseEmployeeValidator.IsWarehouseRoleIdValid(warehouseRoleId))
            throw WarehouseEmployeeErrors.InvalidWarehouseRoleId();
        if (!WarehouseEmployeeValidator.IsAssignedByValid(assignedById))
            throw WarehouseEmployeeErrors.InvalidAssignedBy();

        var assignedAt = DateTime.UtcNow;
        if (!WarehouseEmployeeValidator.IsEndAtValid(assignedAt, endAt))
            throw WarehouseEmployeeErrors.InvalidEndAt();

        Id = Guid.CreateVersion7();
        UserId = userId.Trim();
        WarehouseId = warehouseId;
        WarehousePositionId = warehouseRoleId;
        AssignedById = assignedById.Trim();
        AssignedAt = assignedAt;
        EndAt = endAt;
        Status = WarehouseEmployeeStatus.Active;
    }

    public void ChangePosition(Guid newWarehousePositionId, string updatedBy)
    {
        EnsureCanModify(updatedBy);
        EnsureNotEnded();

        if (!WarehouseEmployeeValidator.IsWarehouseRoleIdValid(newWarehousePositionId))
            throw WarehouseEmployeeErrors.InvalidWarehouseRoleId();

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

        Status = WarehouseEmployeeStatus.Ended;
        Touch(endedById);
    }

    public void Suspend(string endedById)
    {
        EnsureCanModify(endedById);
        EnsureNotEnded();

        if (Status != WarehouseEmployeeStatus.Active)
            throw WarehouseEmployeeErrors.InvalidStatusTransition();

        Status = WarehouseEmployeeStatus.Suspended;
        Touch(endedById);
    }

    public void Reactivate(string endedById)
    {
        EnsureCanModify(endedById);
        EnsureNotEnded();

        if (EndAt <= DateTime.UtcNow)
            throw WarehouseEmployeeErrors.AssignmentAlreadyEnded();

        if (Status != WarehouseEmployeeStatus.Suspended)
            throw WarehouseEmployeeErrors.InvalidStatusTransition();

        Status = WarehouseEmployeeStatus.Active;
        Touch(endedById);
    }
    public void Extend(DateTime newEndAt, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotEnded();

        if (newEndAt <= DateTime.UtcNow || EndAt is null || newEndAt <= EndAt)
            throw WarehouseEmployeeErrors.InvalidEndAt();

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
        if (Status == WarehouseEmployeeStatus.Ended)
            throw WarehouseEmployeeErrors.AssignmentAlreadyEnded();
    }

    private void Touch(string updatedById)
    {
        UpdatedBy = updatedById.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}