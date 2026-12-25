using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Entities;

public class WarehouseLocation
{
    // Hierarchy 
    private readonly List<WarehouseLocation> _children = [];

    [Key]
    public Guid Id { get; private set; }
    public Guid? ParentLocationId { get; private set; }
    [ForeignKey(nameof(ParentLocationId))]
    public WarehouseLocation? ParentLocation { get; private set; }

    [MinLength(WarehouseLocationValidator.NameMinLength), MaxLength(WarehouseLocationValidator.NameMaxLength)]
    public string Name { get; private set; } = null!;

    [MinLength(WarehouseLocationValidator.CodeMinLength), MaxLength(WarehouseLocationValidator.CodeMaxLength)]
    public string Code { get; private set; } = null!;

    public Guid WarehouseId { get; private set; }
    [ForeignKey(nameof(WarehouseId))]
    public Warehouse Warehouse { get; private set; } = null!;

    public Guid LocationTypeId { get; private set; }
    [ForeignKey(nameof(LocationTypeId))]
    public LocationType LocationType { get; private set; } = null!;

    public LocationPurpose LocationPurpose { get; private set; }

    public WarehouseLocationStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public string CreatedById { get; private set; } = null!;
    public DateTime? UpdatedAt { get; private set; }
    public string? UpdatedById { get; private set; }

    public IReadOnlyCollection<WarehouseLocation> Children => _children.AsReadOnly();

    protected WarehouseLocation() { }

    public WarehouseLocation(
        string name,
        string code,
        Guid warehouseId,
        Guid locationTypeId,
        LocationPurpose locationPurpose,
        string createdById,
        Guid? parentLocationId = null)
    {
        if (!WarehouseLocationValidator.IsNameValid(name)) throw WarehouseLocationErrors.InvalidName();
        if (!WarehouseLocationValidator.IsCodeValid(code)) throw WarehouseLocationErrors.InvalidCode();
        if (!WarehouseLocationValidator.IsWarehouseIdValid(warehouseId)) throw WarehouseLocationErrors.InvalidWarehouseId();
        if (!WarehouseLocationValidator.IsLocationTypeIdValid(locationTypeId)) throw WarehouseLocationErrors.InvalidLocationTypeId();
        if (!WarehouseLocationValidator.IsParentLocationIdValid(parentLocationId)) throw WarehouseLocationErrors.InvalidParentLocationId();
        if (!WarehouseLocationValidator.IsPurposeValid(locationPurpose)) throw WarehouseLocationErrors.InvalidLocationPurpose();
        if (!WarehouseLocationValidator.IsCreatedByValid(createdById)) throw WarehouseLocationErrors.InvalidCreatedBy();

        Id = Guid.CreateVersion7();
        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        WarehouseId = warehouseId;
        LocationTypeId = locationTypeId;
        LocationPurpose = locationPurpose;
        ParentLocationId = parentLocationId;
        CreatedById = createdById.Trim();
        CreatedAt = DateTime.UtcNow;
        Status = WarehouseLocationStatus.Draft;
    }

    public void UpdateDetails(string name, LocationPurpose locationPurpose, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (!WarehouseLocationValidator.IsNameValid(name)) throw WarehouseLocationErrors.InvalidName();
        if (!WarehouseLocationValidator.IsPurposeValid(locationPurpose)) throw WarehouseLocationErrors.InvalidLocationPurpose();

        Name = name.Trim();
        LocationPurpose = locationPurpose;
        Touch(updatedById);
    }

    public void ChangeParent(Guid? parentLocationId, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (!WarehouseLocationValidator.IsParentLocationIdValid(parentLocationId))
            throw WarehouseLocationErrors.InvalidParentLocationId();
        if (parentLocationId == Id)
            throw WarehouseLocationErrors.SelfParentNotAllowed();

        ParentLocationId = parentLocationId;
        Touch(updatedById);
    }

    public void ChangeLocationType(Guid locationTypeId, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (!WarehouseLocationValidator.IsLocationTypeIdValid(locationTypeId))
            throw WarehouseLocationErrors.InvalidLocationTypeId();

        LocationTypeId = locationTypeId;
        Touch(updatedById);
    }

    public bool IsActive() => Status == WarehouseLocationStatus.Active;
    public bool IsInactive() => Status == WarehouseLocationStatus.Inactive;
    public bool IsArchived() => Status == WarehouseLocationStatus.Archived;
    public bool IsDraft() => Status == WarehouseLocationStatus.Draft;

    public void Activate(string updatedById)
    {
        EnsureCanModify(updatedById);
        if (IsActive() || IsArchived())
            throw WarehouseLocationErrors.InvalidStatusTransition();

        Status = WarehouseLocationStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(string updatedById)
    {
        EnsureCanModify(updatedById);
        if (!IsActive())
            throw WarehouseLocationErrors.InvalidStatusTransition();

        Status = WarehouseLocationStatus.Inactive;
        Touch(updatedById);
    }

    public void Archive(string updatedById)
    {
        EnsureCanModify(updatedById);
        if (IsActive() || IsArchived())
            throw WarehouseLocationErrors.InvalidStatusTransition();

        Status = WarehouseLocationStatus.Archived;
        Touch(updatedById);
    }

    public void Restore(string updatedById)
    {
        EnsureCanModify(updatedById);
        if (!IsArchived())
            throw WarehouseLocationErrors.InvalidStatusTransition();
        Status = WarehouseLocationStatus.Draft;
        Touch(updatedById);
    }

    private void EnsureCanModify(string updatedById)
    {
        if (string.IsNullOrWhiteSpace(updatedById)) throw WarehouseLocationErrors.InvalidUpdatedBy();

    }
    private void EnsureNotArchived()
    {
        if (IsArchived())
            throw WarehouseLocationErrors.InvalidStatusTransition();
    }
    private void Touch(string updatedById)
    {
        UpdatedById = updatedById.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}