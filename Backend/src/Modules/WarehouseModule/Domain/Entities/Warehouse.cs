using System.ComponentModel.DataAnnotations;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;
using WarehouseModule.Domain.ValueObjects;

namespace WarehouseModule.Domain.Entities;

public class Warehouse
{
    [Key]
    public Guid Id { get; private set; }
    // Info
    [MinLength(WarehouseValidator.NameMinLength), MaxLength(WarehouseValidator.NameMaxLength)]
    public string Name { get; private set; } = null!;
    
    [MinLength(WarehouseValidator.CodeMinLength), MaxLength(WarehouseValidator.CodeMaxLength)]
    public string Code { get; private set; } = null!;
    public Address Address { get; private set; } = null!;
    public WarehouseStatus Status { get; private set; }
    
    // Create
    public DateTime CreatedAt { get; private set; }
    public string CreatedById { get; private set; } = null!;
    
    // Update
    public DateTime? UpdatedAt { get; private set; }
    public string? UpdatedById { get; private set; }

    protected Warehouse() { }

    public Warehouse(string name, string code, Address address, string createdById)
    {
        if (!WarehouseValidator.IsNameValid(name)) throw WarehouseErrors.InvalidName();
        if (!WarehouseValidator.IsCodeValid(code)) throw WarehouseErrors.InvalidCode();
        if (address is null) throw WarehouseErrors.InvalidAddress();
        if (!WarehouseValidator.IsCreatedByValid(createdById)) throw WarehouseErrors.InvalidCreatedBy();

        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        Address = address;
        CreatedById = createdById.Trim();
        CreatedAt = DateTime.UtcNow;
        Status = WarehouseStatus.Draft;
        Id = Guid.CreateVersion7();
    }

    public void UpdateDetails(string name, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();
        if (!WarehouseValidator.IsNameValid(name)) throw WarehouseErrors.InvalidName();

        Name = name.Trim();
        Touch(updatedById);
    }

    public void ChangeAddress(Address address, string updatedById)
    {
        EnsureCanModify(updatedById);
        EnsureNotArchived();

        if (address is null) throw WarehouseErrors.InvalidAddress();

        Address = address;
        Touch(updatedById);
    }
    public bool IsActive() => Status == WarehouseStatus.Active;
    public bool IsInactive() => Status == WarehouseStatus.Inactive;
    public bool IsArchived() => Status == WarehouseStatus.Archived;
    public bool IsDraft() => Status == WarehouseStatus.Draft;


    public void Activate(string updatedById)
    {
        EnsureCanModify(updatedById);

        if (IsActive() || IsArchived())
            throw WarehouseErrors.InvalidStatusTransition();

        Status = WarehouseStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(string updatedById)
    {
        EnsureCanModify(updatedById);
        if (!IsActive())
            throw WarehouseErrors.InvalidStatusTransition();

        Status = WarehouseStatus.Inactive;
        Touch(updatedById);
    }

    public void Archive(string updatedById)
    {
        EnsureCanModify(updatedById);

        if (IsActive() || IsArchived())
            throw WarehouseErrors.InvalidStatusTransition();

        Status = WarehouseStatus.Archived;
        Touch(updatedById);
    }

    public void Restore(string updatedById)
    {
        EnsureCanModify(updatedById);

        if (!IsArchived())
            throw WarehouseErrors.InvalidStatusTransition();

        Status = WarehouseStatus.Draft;
        Touch(updatedById);
    }

    private void EnsureCanModify(string updatedById)
    {
        if (string.IsNullOrWhiteSpace(updatedById)) throw WarehouseErrors.InvalidUpdatedBy();
    }
    private void EnsureNotArchived()
    {
        if (IsArchived())
            throw WarehouseErrors.WarehouseArchived();
    }

    private void Touch(string updatedById)
    {
        UpdatedById = updatedById.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}
