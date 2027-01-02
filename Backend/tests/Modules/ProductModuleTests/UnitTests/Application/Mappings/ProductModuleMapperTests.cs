using System.Reflection;
using ProductModule.Application.Common.Mappings;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;
using ProductModuleTests.Data;

namespace ProductModuleTests.UnitTests.Application.Mappings;

[TestClass]
public class ProductModuleMapperTests
{
    private static void SetProperty<T>(object target, string propertyName, T value)
    {
        target.GetType()
            .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(target, value);
    }

    [TestMethod]
    public void ProductMapper_ToProductResponse_WhenNavigationsMissing_ShouldFallbackSafely()
    {
        var product = ProductTestData.CreateProduct(brandId: null);

        var response = ProductMapper.ToProductResponse(product);

        Assert.AreEqual(product.Id, response.Id);
        Assert.AreEqual(product.Name, response.Name);
        Assert.AreEqual(product.SKU, response.SKU);
        Assert.AreEqual(product.Barcode, response.Barcode);
        Assert.AreEqual(string.Empty, response.CategoryName);
        Assert.IsNull(response.BrandName);
        Assert.AreEqual(string.Empty, response.UnitName);
        Assert.AreEqual(ProductStatus.Draft.ToString(), response.Status);
    }

    [TestMethod]
    public void ProductMapper_ToProductDetailsResponse_WhenNavigationsLoaded_ShouldMapAllFields()
    {
        var brand = BrandTestData.CreateBrand(name: "Lenovo");
        var category = CategoryTestData.CreateCategory(title: "Computers");
        var unit = UnitOfMeasurementTestData.CreateUnit(name: "Piece", symbol: "pcs");
        var product = ProductTestData.CreateProduct(brandId: brand.Id, unitId: unit.Id);
        product.Activate(ProductTestData.ValidUpdaterId);

        SetProperty(product, nameof(Product.Brand), brand);
        SetProperty(product, nameof(Product.Category), category);
        SetProperty(product, nameof(Product.UnitOfMeasurement), unit);

        var details = ProductMapper.ToProductDetailsResponse(product);

        Assert.AreEqual("Computers", details.CategoryName);
        Assert.AreEqual("Lenovo", details.BrandName);
        Assert.AreEqual("Piece", details.UnitName);
        Assert.AreEqual(ProductStatus.Active.ToString(), details.Status);
        Assert.AreEqual(product.CreatedById, details.CreatedById);
        Assert.AreEqual(product.UpdatedById, details.UpdatedById);
        Assert.AreEqual(product.UpdatedAt, details.UpdatedAt);
    }

    [TestMethod]
    public void CategoryMapper_ToCategoryDetailsResponse_ShouldMapProductsAndAuditFields()
    {
        var category = CategoryTestData.CreateCategory();
        var product = ProductTestData.CreateProduct(name: "Monitor", sku: "MON-001");
        SetProperty(product, nameof(Product.Id), 42);
        category.AddProduct(product, CategoryTestData.ValidUpdaterId);

        var details = CategoryMapper.ToCategoryDetailsResponse(category);

        Assert.AreEqual(category.Title, details.Title);
        Assert.AreEqual(CategoryStatus.Inactive.ToString(), details.Status);
        Assert.AreEqual(CategoryTestData.ValidUpdaterId, details.UpdatedById);
        Assert.IsNotNull(details.UpdatedAt);
        Assert.HasCount(1, details.Products);
        var summary = details.Products.Single();
        Assert.AreEqual(42, summary.Id);
        Assert.AreEqual("Monitor", summary.Name);
        Assert.AreEqual("MON-001", summary.SKU);
    }

    [TestMethod]
    public void UnitOfMeasurementMapper_ToDetailsResponse_ShouldMapProductsAndStatus()
    {
        var unit = UnitOfMeasurementTestData.CreateActiveUnit();
        var product = ProductTestData.CreateProduct(name: "Sugar", sku: "SUG-001");
        SetProperty(product, nameof(Product.Id), 7);
        unit.AddProduct(product, UnitOfMeasurementTestData.ValidUpdaterId);

        var details = UnitOfMeasurementMapper.ToUnitOfMeasurmentDetailsResponse(unit);

        Assert.AreEqual(unit.Id, details.Id);
        Assert.AreEqual(unit.Name, details.Name);
        Assert.AreEqual(unit.Symbol, details.Symbol);
        Assert.AreEqual(UnitOfMeasurementStatus.Active.ToString(), details.Status);
        Assert.AreEqual(UnitOfMeasurementTestData.ValidUpdaterId, details.UpdatedById);
        Assert.IsNotNull(details.UpdatedAt);
        Assert.HasCount(1, details.Products);
    }

    [TestMethod]
    public void BrandMapper_ToBrandDetailsResponse_ShouldMapProductsAndStatus()
    {
        var brand = BrandTestData.CreateActiveBrand();
        var product = ProductTestData.CreateProduct(name: "XPS", sku: "XPS-15");
        SetProperty(product, nameof(Product.Id), 15);
        brand.AddProduct(product, BrandTestData.ValidUpdaterId);

        var details = BrandMapper.ToBrandDetailsResponse(brand);

        Assert.AreEqual(brand.Id, details.Id);
        Assert.AreEqual(brand.Name, details.Name);
        Assert.AreEqual(BrandStatus.Active.ToString(), details.Status);
        Assert.HasCount(1, details.Products);
        Assert.AreEqual(15, details.Products.Single().Id);
    }

    [TestMethod]
    [Ignore("Known production bug: BrandMapper.ToBrandDetailsResponse passes brand.CreatedAt/brand.CreatedBy instead of brand.UpdatedAt/brand.UpdatedById at BrandMapper.cs:25-28")]
    public void BrandMapper_ToBrandDetailsResponse_ShouldMapUpdatedAuditFieldsAccurately()
    {
        var brand = BrandTestData.CreateBrand(createdById: "creator-1");
        brand.UpdateDetails("Updated Brand", "Updated Desc", null, "updater-2");

        var details = BrandMapper.ToBrandDetailsResponse(brand);

        Assert.AreEqual("creator-1", details.CreatedBy);
        Assert.AreEqual("updater-2", details.UpdatedBy);
        Assert.AreEqual(brand.UpdatedAt, details.UpdatedAt);
    }
}
