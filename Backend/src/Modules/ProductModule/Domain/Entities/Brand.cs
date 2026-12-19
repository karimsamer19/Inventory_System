using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;
using ProductModule.Domain.Validations;

namespace ProductModule.Domain.Entities;

public class Brand
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public string? LogoUrl { get; private set; }

    // Navigation Property
    public ICollection<Product> Products { get; private set; } = [];

    // Audit Properties
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid CreatedBy { get; private set; }
    public Guid? UpdatedById { get; private set; }
    public BrandStatus Status { get; private set; }

    protected Brand() { }

    public Brand(string name, string? description, string? logoUrl, Guid createdBy)
    {
        if (!BrandValidator.IsNameValid(name))
            throw BrandErrors.InvalidName();

        if (!BrandValidator.IsDescriptionValid(description))
            throw BrandErrors.InvalidDescription();

        if (!BrandValidator.IsLogoUrlValid(logoUrl))
            throw BrandErrors.InvalidLogoUrl();

        if (!BrandValidator.IsCreatedByValid(createdBy))
            throw BrandErrors.InvalidCreatedBy();

        Id = Guid.NewGuid();

        Name = name.Trim();
        Description = description?.Trim();
        LogoUrl = string.IsNullOrWhiteSpace(logoUrl) ? null : logoUrl.Trim();

        CreatedBy = createdBy;
        CreatedAt = DateTime.UtcNow;

        Status = BrandStatus.Inactive;
    }
    public void UpdateDetails(string name, string? description, string? logoUrl, Guid updatedBy)
    {
        EnsureValidUpdater(updatedBy);

        if (!BrandValidator.IsNameValid(name)) throw BrandErrors.InvalidName();
        if (!BrandValidator.IsDescriptionValid(description)) throw BrandErrors.InvalidDescription();
        if (!BrandValidator.IsLogoUrlValid(logoUrl)) throw BrandErrors.InvalidLogoUrl();

        Name = name.Trim();
        Description = description?.Trim();
        LogoUrl = string.IsNullOrWhiteSpace(logoUrl) ? null : logoUrl.Trim();
        Touch(updatedBy);
    }

    public void Activate(Guid updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == BrandStatus.Active) throw BrandErrors.InvalidStatusTransition();

        Status = BrandStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(Guid updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == BrandStatus.Inactive) throw BrandErrors.InvalidStatusTransition();

        Status = BrandStatus.Inactive;
        Touch(updatedById);
    }

    public string ToStatusString()
    {
        return Status switch
        {
            BrandStatus.Active => "Active",
            BrandStatus.Inactive => "Inactive",

            _ => throw BrandErrors.InvalidStatusNotFound(),
        };
    }

    public bool IsActive() => Status == BrandStatus.Active;
    public bool IsInactive() => Status == BrandStatus.Inactive;
    private static void EnsureValidUpdater(Guid updatedById)
    {
        if (updatedById == Guid.Empty) throw BrandErrors.InvalidUpdatedBy();
    }

    private void Touch(Guid updatedById)
    {
        UpdatedById = updatedById;
        UpdatedAt = DateTime.UtcNow;
    }
}