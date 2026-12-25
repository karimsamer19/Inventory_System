using System.ComponentModel.DataAnnotations;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Entities;

public class WarehousePosition
{
    [Key]
    public Guid Id { get; private set; }

    [MinLength(WarehousePositionValidator.NameMinLength), MaxLength(WarehousePositionValidator.NameMaxLength)]
    public string Name { get; private set; } = null!;

    public WarehousePositionStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public string CreatedById { get; private set; } = null!;
    public DateTime? UpdatedAt { get; private set; }
    public string? UpdatedById { get; private set; }

    protected WarehousePosition() { }

    public WarehousePosition(string name, string createdById)
    {
        if (!WarehousePositionValidator.IsNameValid(name))
            throw WarehousePositionErrors.InvalidName();
        if (string.IsNullOrWhiteSpace(createdById))
            throw WarehousePositionErrors.InvalidCreatedBy();

        Id = Guid.CreateVersion7();
        Name = name.Trim();
        Status = WarehousePositionStatus.Active;
        CreatedById = createdById.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public bool IsActive() => Status == WarehousePositionStatus.Active;

    public void UpdateName(string name, string updatedById)
    {
        EnsureValidUser(updatedById);

        if (!WarehousePositionValidator.IsNameValid(name))
            throw WarehousePositionErrors.InvalidName();

        Name = name.Trim();
        Touch(updatedById);
    }

    public void Activate(string updatedById)
    {
        EnsureValidUser(updatedById);

        if (IsActive())
            throw WarehousePositionErrors.InvalidStatusTransition();

        Status = WarehousePositionStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(string updatedById)
    {
        EnsureValidUser(updatedById);

        if (!IsActive())
            throw WarehousePositionErrors.InvalidStatusTransition();

        Status = WarehousePositionStatus.Inactive;
        Touch(updatedById);
    }

    private static void EnsureValidUser(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw WarehousePositionErrors.InvalidUpdatedBy();
    }

    private void Touch(string updatedById)
    {
        UpdatedById = updatedById.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}