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
    public string CreatedBy { get; private set; } = null!;
    public string? UpdatedById { get; private set; }
    public BrandStatus Status { get; private set; }

    protected Brand() { }

    public Brand(string name, string? description, string? logoUrl, string createdBy)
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

    // Info Methods
    public void UpdateDetails(string name, string? description, string? logoUrl, string updatedBy)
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
    // Status Methods
    public void Activate(string updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == BrandStatus.Active) throw BrandErrors.InvalidStatusTransition();

        Status = BrandStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(string updatedById)
    {
        EnsureValidUpdater(updatedById);
        if (Status == BrandStatus.Inactive) throw BrandErrors.InvalidStatusTransition();

        Status = BrandStatus.Inactive;
        Touch(updatedById);
    }

    public bool IsActive() => Status == BrandStatus.Active;
    public bool IsInactive() => Status == BrandStatus.Inactive;

    // Product Methods
    public void AddProduct(Product product, string updateBy)
    {
        EnsureValidUpdater(updateBy);

        if (!CategoryValidator.IsProductValid(product))
            throw CategoryErrors.InvalidProduct();

        if (CategoryValidator.IsProductExists(Products, product.Id))
            throw CategoryErrors.ProductAlreadyExists();

        Products.Add(product);
        Touch(updateBy);
    }
    public void RemoveProduct(Product product, string updateBy)
    {
        EnsureValidUpdater(updateBy);
        if (!CategoryValidator.IsProductValid(product))
            throw CategoryErrors.InvalidProduct();

        if (!CategoryValidator.IsProductExists(Products, product.Id))
            throw CategoryErrors.ProductNotFound();

        Products.Add(product);
        Touch(updateBy);
    }
    private static void EnsureValidUpdater(string updatedById)
    {
        if (string.IsNullOrWhiteSpace(updatedById)) throw BrandErrors.InvalidUpdatedBy();
    }

    private void Touch(string updatedById)
    {
        UpdatedById = updatedById;
        UpdatedAt = DateTime.UtcNow;
    }
}