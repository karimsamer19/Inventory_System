namespace ProductModule.Domain.Validations;


public static class ProductValidator
{
    public const int NameMinLength = 3;
    public const int NameMaxLength = 100;

    public const int SkuMinLength = 3;
    public const int SkuMaxLength = 50;

    public const int DescriptionMaxLength = 500;

    public const int BarcodeMinLength = 3;
    public const int BarcodeMaxLength = 100;

    public static bool IsNameValid(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var value = name.Trim();
        return value.Length >= NameMinLength && value.Length <= NameMaxLength;
    }

    public static bool IsSkuValid(string? sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return false;

        var value = sku.Trim();
        return value.Length >= SkuMinLength && value.Length <= SkuMaxLength;
    }

    public static bool IsDescriptionValid(string? description)
    {
        if (description is null)
            return true;

        return description.Trim().Length <= DescriptionMaxLength;
    }

    public static bool IsBarcodeValid(string? barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return true;

        var value = barcode.Trim();

        return value.Length >= BarcodeMinLength && value.Length <= BarcodeMaxLength;
    }

    public static bool IsCategoryIdValid(int categoryId) => categoryId > 0;

    public static bool IsBrandIdValid(Guid? brandId)
        => brandId is null || brandId != Guid.Empty;

    public static bool IsUnitOfMeasurementIdValid(Guid unitOfMeasurementId)
        => unitOfMeasurementId != Guid.Empty;

    public static bool IsCreatedByValid(string createdBy)
        => !string.IsNullOrWhiteSpace(createdBy);
}