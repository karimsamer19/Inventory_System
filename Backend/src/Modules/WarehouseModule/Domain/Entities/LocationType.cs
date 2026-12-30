using System.ComponentModel.DataAnnotations;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Entities;

public class LocationType
{
    private readonly List<LocationTypeRule> _allowedChildren = [];

    [Key]
    public Guid Id { get; private set; }

    [MinLength(LocationTypeValidator.NameMinLength), MaxLength(LocationTypeValidator.NameMaxLength)]
    public string Name { get; private set; } = null!;

    public LocationTypeStatus Status { get; private set; }

    public bool CanStoreStock { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public string CreatedById { get; private set; } = null!;
    public DateTime? UpdatedAt { get; private set; }
    public string? UpdatedById { get; private set; }

    public IReadOnlyCollection<LocationTypeRule> AllowedChildren => _allowedChildren.AsReadOnly();

    protected LocationType() { }

    public LocationType(string name, bool canStoreStock, string createdById)
    {
        if (!LocationTypeValidator.IsNameValid(name)) throw LocationTypeErrors.InvalidName();
        if (!LocationTypeValidator.IsCreatedByValid(createdById)) throw LocationTypeErrors.InvalidCreatedBy();

        Id = Guid.NewGuid();
        Name = name.Trim();
        CanStoreStock = canStoreStock;
        CreatedById = createdById.Trim();
        CreatedAt = DateTime.UtcNow;
        Status = LocationTypeStatus.Draft;
    }

    public bool IsActive() => Status == LocationTypeStatus.Active;
    public bool IsInactive() => Status == LocationTypeStatus.Inactive;
    public bool IsArchived() => Status == LocationTypeStatus.Archived;
    public bool IsDraft() => Status == LocationTypeStatus.Draft;

    public void UpdateDetails(string name, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (!LocationTypeValidator.IsNameValid(name)) throw LocationTypeErrors.InvalidName();

        Name = name.Trim();
        Touch(updatedById);
    }

    public void AddAllowedChild(Guid childTypeId, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (_allowedChildren.Any(r => r.ChildTypeId == childTypeId))
            throw LocationTypeErrors.AllowedChildAlreadyExists();
        if (childTypeId == Id)
            throw LocationTypeErrors.CannotContainItself();

        var rule = new LocationTypeRule(Id, childTypeId);
        _allowedChildren.Add(rule);
        Touch(updatedById);
    }

    public void RemoveAllowedChild(Guid childTypeId, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        var rule = _allowedChildren.FirstOrDefault(r => r.ChildTypeId == childTypeId)
            ?? throw LocationTypeErrors.AllowedChildNotFound();

        _allowedChildren.Remove(rule);
        Touch(updatedById);
    }

    public void Activate(string updatedById)
    {
        EnsureCanModify(updatedById);

        if (IsActive() || IsArchived())
            throw LocationTypeErrors.InvalidStatusTransition();

        Status = LocationTypeStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(string updatedById)
    {
        EnsureCanModify(updatedById);

        if (!IsActive())
            throw LocationTypeErrors.InvalidStatusTransition();

        Status = LocationTypeStatus.Inactive;
        Touch(updatedById);
    }

    public void Archive(string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (IsActive())
            throw LocationTypeErrors.InvalidStatusTransition();

        Status = LocationTypeStatus.Archived;
        Touch(updatedById);
    }

    public void Restore(string updatedById)
    {
        EnsureCanModify(updatedById);

        if (!IsArchived())
            throw LocationTypeErrors.InvalidStatusTransition();

        Status = LocationTypeStatus.Draft;
        Touch(updatedById);
    }

    // Stock
    public void EnableStockStorage(string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        CanStoreStock = true;
        Touch(updatedById);
    }

    public void DisableStockStorage(string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        CanStoreStock = false;
        Touch(updatedById);
    }
    private void EnsureCanModify(string updatedById)
    {
        if (string.IsNullOrWhiteSpace(updatedById)) throw LocationTypeErrors.InvalidUpdatedBy();
    }
    private void EnsureNotArchived()
    {
        if (Status == LocationTypeStatus.Archived)
            throw LocationTypeErrors.LocationTypeArchived();

    }

    private void Touch(string updatedById)
    {
        UpdatedById = updatedById.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}