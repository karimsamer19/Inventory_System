using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;
using ProductModule.Domain.Validations;

namespace ProductModule.Domain.Entities;

public class Product
{
    [Key]
    public int Id { get; private set; }

    [MinLength(ProductValidator.NameMinLength), MaxLength(ProductValidator.NameMaxLength)]
    public string Name { get; private set; } = null!;
    [MaxLength(ProductValidator.DescriptionMaxLength)]
    public string? Description { get; private set; }
    [MinLength(ProductValidator.SkuMinLength), MaxLength(ProductValidator.SkuMaxLength)]
    public string SKU { get; private set; } = null!;

    // Category
    public int CategoryId { get; private set; }
    [ForeignKey(nameof(CategoryId))]
    public Category Category { get; private set; } = null!;

    // Brand
    public Guid? BrandId { get; private set; }
    [ForeignKey(nameof(BrandId))]
    public Brand? Brand { get; private set; } = null!;

    // Unit of Measurement 
    public Guid UnitOfMeasurementId { get; private set; }
    [ForeignKey(nameof(UnitOfMeasurementId))]
    public UnitOfMeasurement UnitOfMeasurement { get; private set; } = null!;

    [MaxLength(ProductValidator.BarcodeMaxLength)]
    public string? Barcode { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid CreatedById { get; private set; }
    public Guid? UpdatedById { get; private set; }
    public ProductStatus Status { get; private set; }

    protected Product() { }
    public Product(
        string name, string? description, string sku, string? barcode, Guid? brandId,
        int categoryId, Guid createdById, Guid unitOfMeasurementId
        )
    {
        if (!ProductValidator.IsNameValid(name)) throw ProductErrors.InvalidName();

        if (!ProductValidator.IsDescriptionValid(description)) throw ProductErrors.InvalidDescription();

        if (!ProductValidator.IsSkuValid(sku)) throw ProductErrors.InvalidSku();

        if (!ProductValidator.IsBarcodeValid(barcode)) throw ProductErrors.InvalidBarcode();

        if (!ProductValidator.IsCategoryIdValid(categoryId)) throw ProductErrors.InvalidCategoryId();

        if (!ProductValidator.IsCreatedByValid(createdById)) throw ProductErrors.InvalidCreatedBy();

        if (!ProductValidator.IsUnitOfMeasurementIdValid(unitOfMeasurementId)) throw ProductErrors.InvalidUnitOfMeasurementId();

        if (!ProductValidator.IsBrandIdValid(brandId)) throw ProductErrors.InvalidBrandId();

        Name = name.Trim();
        Description = description?.Trim();
        SKU = sku.Trim();

        Barcode = barcode?.Trim();
        CategoryId = categoryId;
        BrandId = brandId;

        CreatedById = createdById;
        UnitOfMeasurementId = unitOfMeasurementId;

        CreatedAt = DateTime.UtcNow;
        Status = ProductStatus.Draft;

    }


    public void UpdateDetails(string name, string? description, Guid updatedById)
    {
        EnsureCanModify(updatedById);

        name = name?.Trim()!;
        description = description?.Trim();

        if (!ProductValidator.IsNameValid(name)) throw ProductErrors.InvalidName();
        if (!ProductValidator.IsDescriptionValid(description)) throw ProductErrors.InvalidDescription();

        Name = name;
        Description = description;
        Touch(updatedById);
    }



    public void ChangeSku(string sku, Guid updatedById)
    {
        EnsureCanModify(updatedById);

        sku = sku?.Trim()!;
        if (!ProductValidator.IsSkuValid(sku)) throw ProductErrors.InvalidSku();

        SKU = sku;
        Touch(updatedById);
    }

    public void ChangeBarcode(string? barcode, Guid updatedById)
    {
        EnsureCanModify(updatedById);

        barcode = barcode?.Trim();
        if (!ProductValidator.IsBarcodeValid(barcode)) throw ProductErrors.InvalidBarcode();

        Barcode = barcode;
        Touch(updatedById);
    }

    public void ChangeCategory(int categoryId, Guid updatedById)
    {
        EnsureCanModify(updatedById);
        if (!ProductValidator.IsCategoryIdValid(categoryId)) throw ProductErrors.InvalidCategoryId();

        CategoryId = categoryId;
        Touch(updatedById);
    }

    public void ChangeBrand(Guid? brandId, Guid updatedById)
    {
        EnsureCanModify(updatedById);
        if (!ProductValidator.IsBrandIdValid(brandId)) throw ProductErrors.InvalidBrandId();

        BrandId = brandId;
        Touch(updatedById);
    }

    public void ChangeUnitOfMeasurement(Guid unitId, Guid updatedById)
    {
        EnsureCanModify(updatedById);
        if (!ProductValidator.IsUnitOfMeasurementIdValid(unitId))
            throw ProductErrors.InvalidUnitOfMeasurementId();

        UnitOfMeasurementId = unitId;
        Touch(updatedById);
    }

    public void Activate(Guid updatedById)
    {
        EnsureCanModify(updatedById);
        if (Status is not (ProductStatus.Draft or ProductStatus.Inactive))
            throw ProductErrors.InvalidStatusTransition();

        Status = ProductStatus.Active;
        Touch(updatedById);
    }

    public void Deactivate(Guid updatedById)
    {
        EnsureCanModify(updatedById);
        if (Status != ProductStatus.Active) throw ProductErrors.InvalidStatusTransition();

        Status = ProductStatus.Inactive;
        Touch(updatedById);
    }
    public void Restore(Guid updatedById)
    {
        if (updatedById == Guid.Empty) throw ProductErrors.InvalidUpdatedBy();
        if (Status != ProductStatus.Archived) throw ProductErrors.InvalidStatusTransition();

        Status = ProductStatus.Draft;
        Touch(updatedById);
    }

    public void Archive(Guid updatedById)
    {
        EnsureCanModify(updatedById);
        if (Status == ProductStatus.Active) throw ProductErrors.InvalidStatusTransition();
        Status = ProductStatus.Archived;
        Touch(updatedById);
    }

    public string ToStatusString()
    {
        return Status switch
        {
            ProductStatus.Draft => "Draft",
            ProductStatus.Active => "Active",
            ProductStatus.Inactive => "Inactive",
            ProductStatus.Archived => "Archived",

            _ => throw ProductErrors.InvalidStatusNotFound(),
        };
    }

    private void EnsureCanModify(Guid updatedById)
    {
        if (updatedById == Guid.Empty) throw ProductErrors.InvalidUpdatedBy();
        if (Status == ProductStatus.Archived) throw ProductErrors.ProductArchived();
    }

    private void Touch(Guid updatedById)
    {
        UpdatedById = updatedById;
        UpdatedAt = DateTime.UtcNow;
    }


}
