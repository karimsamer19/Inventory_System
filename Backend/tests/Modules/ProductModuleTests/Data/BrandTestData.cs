using ProductModule.Domain.Entities;

namespace ProductModuleTests.Data;

public static class BrandTestData
{
    public static readonly string ValidCreatorId = Guid.NewGuid().ToString();
    public static readonly string ValidUpdaterId = Guid.NewGuid().ToString();

    public const string ValidName = "Dell";
    public const string ValidDescription = "Computer manufacturer";
    public const string ValidLogoUrl = "https://example.com/logo.png";

    public static Brand CreateBrand(
        string name = ValidName,
        string? description = ValidDescription,
        string? logoUrl = ValidLogoUrl,
        string? createdById = null)
    {
        return new Brand(name, description, logoUrl, createdById ?? ValidCreatorId);
    }

    public static Brand CreateActiveBrand()
    {
        var brand = CreateBrand();
        brand.Activate(ValidUpdaterId);
        return brand;
    }
}