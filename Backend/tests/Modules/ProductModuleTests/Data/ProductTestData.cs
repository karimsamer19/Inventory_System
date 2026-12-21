using ProductModule.Domain.Entities;

namespace ProductModuleTests.Data;

public static class ProductTestData
{
    public static readonly string ValidCreatorId = Guid.NewGuid().ToString();
    public static readonly string ValidUpdaterId = Guid.NewGuid().ToString();
    public static readonly Guid ValidBrandId = Guid.NewGuid();
    public static readonly Guid ValidUnitId = Guid.NewGuid();

    public const int ValidCategoryId = 1;
    public const string ValidName = "Laptop";
    public const string ValidDescription = "Business laptop";
    public const string ValidSku = "SKU-001";
    public const string ValidBarcode = "6221234567890";

    public static Product CreateProduct(
        string name = ValidName,
        string? description = ValidDescription,
        string sku = ValidSku,
        string? barcode = ValidBarcode,
        Guid? brandId = null,
        int categoryId = ValidCategoryId,
        string? createdById = null,
        Guid? unitId = null)
    {
        return new Product(
            name: name,
            description: description,
            sku: sku,
            barcode: barcode,
            brandId: brandId,
            categoryId: categoryId,
            createdById: createdById ?? ValidCreatorId,
            unitOfMeasurementId: unitId ?? ValidUnitId);
    }

    public static Product CreateActiveProduct()
    {
        var product = CreateProduct();
        product.Activate(ValidUpdaterId);
        return product;
    }

    public static Product CreateArchivedProduct()
    {
        var product = CreateProduct();
        product.Archive(ValidUpdaterId);
        return product;
    }
}