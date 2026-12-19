using ProductModule.Domain.Validations;


namespace ProductModule.Domain.Errors;

public static class ProductErrors
{
    public static DomainException InvalidName() =>
        CommonErrors.InvalidString(
            "Product name",
            ProductValidator.NameMinLength,
            ProductValidator.NameMaxLength);

    public static DomainException InvalidSku() =>
        CommonErrors.InvalidString(
            "Product SKU",
            ProductValidator.SkuMinLength,
            ProductValidator.SkuMaxLength);

    public static DomainException InvalidDescription() =>
        new($"Product description cannot exceed {ProductValidator.DescriptionMaxLength} characters.");

    public static DomainException InvalidBarcode() =>
        CommonErrors.InvalidString(
            "Product barcode", ProductValidator.BarcodeMinLength, ProductValidator.BarcodeMaxLength);

    public static DomainException InvalidCategoryId() =>
        CommonErrors.InvalidId("Category");

    public static DomainException InvalidBrandId() =>
        CommonErrors.InvalidId("Brand");

    public static DomainException InvalidUnitOfMeasurementId() =>
        CommonErrors.InvalidId("Unit of Measurement");

    public static DomainException InvalidCreatedBy() =>
        CommonErrors.InvalidId("Created By");

    public static DomainException InvalidUpdatedBy() =>
        new("UpdatedById is required.");

    public static DomainException InvalidStatusTransition() =>
        new("The product status cannot be changed from its current state.");

    public static DomainException ProductArchived() =>
        new("Archived products cannot be modified.");
    public static DomainException InvalidStatusNotFound() =>
        new("The status is not Found.");
}