using System.ComponentModel.DataAnnotations;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Entities;

public class Position
{
    [Key]
    public Guid Id { get; private set; }

    [MinLength(PositionValidator.NameMinLength), MaxLength(PositionValidator.NameMaxLength)]
    public string Name { get; private set; } = null!;

    public PositionStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public string CreatedById { get; private set; } = null!;
    public DateTime? UpdatedAt { get; private set; }
    public string? UpdatedById { get; private set; }

    protected Position() { }

    public Position(string name, string createdById)
    {
        if (!PositionValidator.IsNameValid(name))
            throw PositionErrors.InvalidName();
        if (string.IsNullOrWhiteSpace(createdById))
            throw PositionErrors.InvalidCreatedBy();

        Id = Guid.CreateVersion7();
        Name = name.Trim();
        Status = PositionStatus.Active;
        CreatedById = createdById.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public bool IsActive() => Status == PositionStatus.Active;
    public bool IsInactive() => Status == PositionStatus.Inactive;

    public void UpdateName(string name, string updatedById)
    {
        EnsureValidUser(updatedById);

        if (!PositionValidator.IsNameValid(name))
            throw PositionErrors.InvalidName();

        Name = name.Trim();
        Touch(updatedById);
    }

    public void Activate(string updatedById)
    {
        EnsureValidUser(updatedById);

        if (IsActive())
            throw PositionErrors.InvalidStatusTransition();

        Status = PositionStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(string updatedById)
    {
        EnsureValidUser(updatedById);

        if (!IsActive())
            throw PositionErrors.InvalidStatusTransition();

        Status = PositionStatus.Inactive;
        Touch(updatedById);
    }

    private static void EnsureValidUser(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw PositionErrors.InvalidUpdatedBy();
    }

    private void Touch(string updatedById)
    {
        UpdatedById = updatedById.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}