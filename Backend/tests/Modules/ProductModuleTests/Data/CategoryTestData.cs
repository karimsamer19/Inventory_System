
using ProductModule.Domain.Entities;
namespace ProductModuleTests.Data;


public static class CategoryTestData
{
    public static readonly Guid ValidCreatorId = Guid.NewGuid();
    public static readonly Guid ValidUpdaterId = Guid.NewGuid();

    public const string ValidTitle = "Electronics";
    public const string ValidDescription = "Electronic devices";

    public static Category CreateCategory(
        string title = ValidTitle,
        string? description = ValidDescription,
        Guid? createdById = null)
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
