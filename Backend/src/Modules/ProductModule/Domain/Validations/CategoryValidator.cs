using ProductModule.Domain.Entities;

namespace ProductModule.Domain.Validations;

public static class CategoryValidator
{
    public const int TitleMinLength = 3;
    public const int TitleMaxLength = 100;

    public const int DescriptionMaxLength = 500;

    public static bool IsTitleValid(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return false;

        var value = title.Trim();

        return value.Length >= TitleMinLength &&
            value.Length <= TitleMaxLength;
    }

    public static bool IsDescriptionValid(string? description)
    {
        if (description is null)
            return true;

        return description.Trim().Length <= DescriptionMaxLength;
    }

    public static bool IsCreatedByValid(string createdById)
        => !string.IsNullOrWhiteSpace(createdById);

    public static bool IsProductValid(Product product)
    {
        return product is not null && product.Id > 0 && product.CategoryId > 0;
    }
    public static bool IsProductExists(ICollection<Product> products, int productId)
    {
        return products.Any(product => product.Id == productId);
    }
}