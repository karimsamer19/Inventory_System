using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Entities;

public class Location
{
    // Hierarchy 
    private readonly List<Location> _children = [];

    [Key]
    public Guid Id { get; private set; }
    public Guid? ParentLocationId { get; private set; }
    [ForeignKey(nameof(ParentLocationId))]
    public Location? ParentLocation { get; private set; }

    [MinLength(LocationValidator.NameMinLength), MaxLength(LocationValidator.NameMaxLength)]
    public string Name { get; private set; } = null!;

    [MinLength(LocationValidator.CodeMinLength), MaxLength(LocationValidator.CodeMaxLength)]
    public string Code { get; private set; } = null!;

    public Guid WarehouseId { get; private set; }
    [ForeignKey(nameof(WarehouseId))]
    public Warehouse Warehouse { get; private set; } = null!;

    public Guid LocationTypeId { get; private set; }
    [ForeignKey(nameof(LocationTypeId))]
    public LocationType LocationType { get; private set; } = null!;

    public LocationPurpose LocationPurpose { get; private set; }

    public LocationStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public string CreatedById { get; private set; } = null!;
    public DateTime? UpdatedAt { get; private set; }
    public string? UpdatedById { get; private set; }

    public IReadOnlyCollection<Location> Children => _children.AsReadOnly();

    protected Location() { }

    public Location(
        string name,
        string code,
        Guid warehouseId,
        Guid locationTypeId,
        LocationPurpose locationPurpose,
        string createdById,
        Guid? parentLocationId = null)
    {
        if (!LocationValidator.IsNameValid(name)) throw LocationErrors.InvalidName();
        if (!LocationValidator.IsCodeValid(code)) throw LocationErrors.InvalidCode();
        if (!LocationValidator.IsWarehouseIdValid(warehouseId)) throw LocationErrors.InvalidWarehouseId();
        if (!LocationValidator.IsLocationTypeIdValid(locationTypeId)) throw LocationErrors.InvalidLocationTypeId();
        if (!LocationValidator.IsParentLocationIdValid(parentLocationId)) throw LocationErrors.InvalidParentLocationId();
        if (!LocationValidator.IsPurposeValid(locationPurpose)) throw LocationErrors.InvalidLocationPurpose();
        if (!LocationValidator.IsCreatedByValid(createdById)) throw LocationErrors.InvalidCreatedBy();

        Id = Guid.CreateVersion7();
        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        WarehouseId = warehouseId;
        LocationTypeId = locationTypeId;
        LocationPurpose = locationPurpose;
        ParentLocationId = parentLocationId;
        CreatedById = createdById.Trim();
        CreatedAt = DateTime.UtcNow;
        Status = LocationStatus.Draft;
    }

    public void UpdateDetails(string name, LocationPurpose locationPurpose, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (!LocationValidator.IsNameValid(name)) throw LocationErrors.InvalidName();
        if (!LocationValidator.IsPurposeValid(locationPurpose)) throw LocationErrors.InvalidLocationPurpose();

        Name = name.Trim();
        LocationPurpose = locationPurpose;
        Touch(updatedById);
    }

    public void ChangeParent(Guid? parentLocationId, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (!LocationValidator.IsParentLocationIdValid(parentLocationId))
            throw LocationErrors.InvalidParentLocationId();
        if (parentLocationId == Id)
            throw LocationErrors.SelfParentNotAllowed();

        ParentLocationId = parentLocationId;
        Touch(updatedById);
    }

    public void ChangeLocationType(Guid locationTypeId, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (!LocationValidator.IsLocationTypeIdValid(locationTypeId))
            throw LocationErrors.InvalidLocationTypeId();

        LocationTypeId = locationTypeId;
        Touch(updatedById);
    }

    public bool IsActive() => Status == LocationStatus.Active;
    public bool IsInactive() => Status == LocationStatus.Inactive;
    public bool IsArchived() => Status == LocationStatus.Archived;
    public bool IsDraft() => Status == LocationStatus.Draft;

    public void Activate(string updatedById)
    {
        EnsureCanModify(updatedById);
        if (IsActive() || IsArchived())
            throw LocationErrors.InvalidStatusTransition();

        Status = LocationStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(string updatedById)
    {
        EnsureCanModify(updatedById);
        if (!IsActive())
            throw LocationErrors.InvalidStatusTransition();

        Status = LocationStatus.Inactive;
        Touch(updatedById);
    }

    public void Archive(string updatedById)
    {
        EnsureCanModify(updatedById);
        if (IsActive() || IsArchived())
            throw LocationErrors.InvalidStatusTransition();

        Status = LocationStatus.Archived;
        Touch(updatedById);
    }

    public void Restore(string updatedById)
    {
        EnsureCanModify(updatedById);
        if (!IsArchived())
            throw LocationErrors.InvalidStatusTransition();
        Status = LocationStatus.Draft;
        Touch(updatedById);
    }

    private void EnsureCanModify(string updatedById)
    {
        if (string.IsNullOrWhiteSpace(updatedById)) throw LocationErrors.InvalidUpdatedBy();

    }
    private void EnsureNotArchived()
    {
        if (IsArchived())
            throw LocationErrors.InvalidStatusTransition();
    }
    private void Touch(string updatedById)
    {
        UpdatedById = updatedById.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}