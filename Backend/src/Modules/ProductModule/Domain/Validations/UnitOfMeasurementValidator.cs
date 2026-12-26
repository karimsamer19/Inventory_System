using ProductModule.Domain.Entities;

namespace ProductModule.Domain.Validations;

public static class UnitOfMeasurementValidator
{
    public const int NameMinLength = 2;
    public const int NameMaxLength = 100;

    public const int SymbolMinLength = 1;
    public const int SymbolMaxLength = 10;

    public const int DescriptionMaxLength = 500;

    public static bool IsNameValid(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        name = name.Trim();
        return name.Length >= NameMinLength && name.Length <= NameMaxLength;
    }

    public static bool IsSymbolValid(string? symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            return false;

        symbol = symbol.Trim();
        return symbol.Length >= SymbolMinLength && symbol.Length <= SymbolMaxLength;
    }

    public static bool IsDescriptionValid(string? description)
    {
        if (description is null)
            return true;

        return description.Trim().Length <= DescriptionMaxLength;
    }

    public static bool IsCreatedByValid(string createdById)
    {
        return !string.IsNullOrWhiteSpace(createdById);
    }
    public static bool IsProductValid(Product product)
    {
        return product is not null && product.Id > 0 && product.CategoryId > 0;
    }
    public static bool IsProductExists(ICollection<Product> products, int productId)
    {
        return products.Any(product => product.Id == productId);
    }
}