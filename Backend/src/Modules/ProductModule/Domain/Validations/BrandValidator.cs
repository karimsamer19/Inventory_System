using ProductModule.Domain.Entities;

namespace ProductModule.Domain.Validations;

public static class BrandValidator
{
    public const int NameMinLength = 1;
    public const int NameMaxLength = 100;

    public const int DescriptionMaxLength = 500;
    public const int LogoUrlMaxLength = 2048;

    public static bool IsNameValid(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        name = name.Trim();

        return name.Length >= NameMinLength &&
               name.Length <= NameMaxLength;
    }

    public static bool IsDescriptionValid(string? description)
    {
        return description is null ||
               description.Trim().Length <= DescriptionMaxLength;
    }

    public static bool IsLogoUrlValid(string? logoUrl)
    {
        if (logoUrl is null)
            return true;

        if (string.IsNullOrWhiteSpace(logoUrl))
            return false;

        return logoUrl.Trim().Length <= LogoUrlMaxLength &&
               Uri.TryCreate(logoUrl, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttp ||
                uri.Scheme == Uri.UriSchemeHttps);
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