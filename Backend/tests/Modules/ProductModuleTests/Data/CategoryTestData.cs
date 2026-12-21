
using ProductModule.Domain.Entities;
namespace ProductModuleTests.Data;


public static class CategoryTestData
{
    public static readonly string ValidCreatorId = Guid.NewGuid().ToString();
    public static readonly string ValidUpdaterId = Guid.NewGuid().ToString();

    public const string ValidTitle = "Electronics";
    public const string ValidDescription = "Electronic devices";

    public static Category CreateCategory(
        string title = ValidTitle,
        string? description = ValidDescription,
        string? createdById = null)
    {
        return new Category(title, description, createdById ?? ValidCreatorId);
    }

    public static Category CreateActiveCategory()
    {
        var category = CreateCategory();
        category.Activate(ValidUpdaterId);
        return category;
    }
}
