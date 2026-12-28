using BuildingBlocks.Application.Authorization;

namespace ProductModule.Application.Authorization;

public static class ProductPermissions
{
    public const string ProductsView = "product.view";
    public const string ProductsCreate = "product.create";
    public const string ProductsUpdate = "product.update";
    public const string ProductsDelete = "product.delete";

    public const string CategoriesView = "category.view";
    public const string CategoriesCreate = "category.create";
    public const string CategoriesUpdate = "category.update";
    public const string CategoriesDelete = "category.delete";
    public const string CategoriesManageProducts = "category.manage_products";

    public const string BrandsView = "brand.view";
    public const string BrandsCreate = "brand.create";
    public const string BrandsUpdate = "brand.update";
    public const string BrandsDelete = "brand.delete";
    public const string BrandsManageProducts = "brand.manage_products";

    public const string UnitsView = "unit.view";
    public const string UnitsCreate = "unit.create";
    public const string UnitsUpdate = "unit.update";
    public const string UnitsDelete = "unit.delete";
    public const string UnitsManageProducts = "unit.manage_products";

    public static IReadOnlyCollection<string> All { get; } = new[]
    {
        ProductsView,
        ProductsCreate,
        ProductsUpdate,
        ProductsDelete,
        CategoriesView,
        CategoriesCreate,
        CategoriesUpdate,
        CategoriesDelete,
        CategoriesManageProducts,
        BrandsView,
        BrandsCreate,
        BrandsUpdate,
        BrandsDelete,
        BrandsManageProducts,
        UnitsView,
        UnitsCreate,
        UnitsUpdate,
        UnitsDelete,
        UnitsManageProducts,
    };
}

public sealed class ProductPermissionProvider : IPermissionProvider
{
    public IReadOnlyCollection<string> Permissions => ProductPermissions.All;
}
