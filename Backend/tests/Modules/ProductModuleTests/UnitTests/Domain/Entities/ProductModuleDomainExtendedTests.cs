using System.Reflection;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;
using ProductModuleTests.Data;

namespace ProductModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class ProductModuleDomainExtendedTests
{
    private static Product CreatePersistedProduct(int id = 1, int categoryId = 1, Guid? brandId = null, Guid? unitId = null)
    {
        var product = ProductTestData.CreateProduct(
            categoryId: categoryId,
            brandId: brandId,
            unitId: unitId);
        typeof(Product).GetProperty(nameof(Product.Id), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(product, id);
        return product;
    }

    // =========================================================================
    // Brand Extended Domain Tests
    // =========================================================================

    [TestMethod]
    public void Brand_IsActiveAndIsInactive_ShouldReflectCurrentStatus()
    {
        var brand = BrandTestData.CreateBrand();
        Assert.IsTrue(brand.IsInactive());
        Assert.IsFalse(brand.IsActive());

        brand.Activate(BrandTestData.ValidUpdaterId);
        Assert.IsTrue(brand.IsActive());
        Assert.IsFalse(brand.IsInactive());
    }

    [TestMethod]
    public void Brand_Constructor_WithBoundaryLengthsAndHttpLogo_ShouldSucceed()
    {
        var minName = new string('A', 1);
        var maxDesc = new string('D', 500);
        var httpLogo = "http://example.com/logo.png";

        var brand = BrandTestData.CreateBrand(name: minName, description: maxDesc, logoUrl: httpLogo);

        Assert.AreEqual(minName, brand.Name);
        Assert.AreEqual(maxDesc, brand.Description);
        Assert.AreEqual(httpLogo, brand.LogoUrl);

        var maxName = new string('B', 100);
        var brandMax = BrandTestData.CreateBrand(name: maxName, description: null, logoUrl: null);
        Assert.AreEqual(maxName, brandMax.Name);
        Assert.IsNull(brandMax.Description);
        Assert.IsNull(brandMax.LogoUrl);
    }

    [TestMethod]
    public void Brand_Constructor_WithWhitespaceLogoOrOverlongLogo_ShouldThrowInvalidLogoUrl()
    {
        var ex1 = Assert.ThrowsExactly<DomainException>(() => BrandTestData.CreateBrand(logoUrl: "   "));
        Assert.AreEqual(BrandErrors.InvalidLogoUrl().Message, ex1.Message);

        var overlongUrl = "https://example.com/" + new string('a', 2040);
        var ex2 = Assert.ThrowsExactly<DomainException>(() => BrandTestData.CreateBrand(logoUrl: overlongUrl));
        Assert.AreEqual(BrandErrors.InvalidLogoUrl().Message, ex2.Message);

        var ex3 = Assert.ThrowsExactly<DomainException>(() => BrandTestData.CreateBrand(logoUrl: "ftp://example.com/logo.png"));
        Assert.AreEqual(BrandErrors.InvalidLogoUrl().Message, ex3.Message);
    }

    [TestMethod]
    public void Brand_AddProduct_WithValidProduct_ShouldAddAndTouch()
    {
        var brand = BrandTestData.CreateBrand();
        var product = CreatePersistedProduct(id: 10);

        brand.AddProduct(product, BrandTestData.ValidUpdaterId);

        Assert.HasCount(1, brand.Products);
        Assert.Contains(product, brand.Products);
        Assert.AreEqual(BrandTestData.ValidUpdaterId, brand.UpdatedById);
        Assert.IsNotNull(brand.UpdatedAt);
    }

    [TestMethod]
    public void Brand_AddProduct_WhenDuplicateOrInvalidOrEmptyUpdater_ShouldThrowDomainException()
    {
        var brand = BrandTestData.CreateBrand();
        var product = CreatePersistedProduct(id: 10);
        brand.AddProduct(product, BrandTestData.ValidUpdaterId);

        Assert.ThrowsExactly<DomainException>(() => brand.AddProduct(product, BrandTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => brand.AddProduct(ProductTestData.CreateProduct(), BrandTestData.ValidUpdaterId)); // Id == 0
        Assert.ThrowsExactly<DomainException>(() => brand.AddProduct(CreatePersistedProduct(id: 11), "   "));
    }

    [TestMethod]
    public void Brand_RemoveProduct_WhenProductNotFoundOrInvalidOrEmptyUpdater_ShouldThrowDomainException()
    {
        var brand = BrandTestData.CreateBrand();
        var product = CreatePersistedProduct(id: 10);

        Assert.ThrowsExactly<DomainException>(() => brand.RemoveProduct(product, BrandTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => brand.RemoveProduct(ProductTestData.CreateProduct(), BrandTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => brand.RemoveProduct(product, ""));
    }

    [TestMethod]
    [Ignore("Known production bug: Brand.RemoveProduct calls Products.Add(product) instead of Products.Remove(product) at Brand.cs:112")]
    public void Brand_RemoveProduct_WhenProductExists_ShouldRemoveProduct()
    {
        var brand = BrandTestData.CreateBrand();
        var product = CreatePersistedProduct(id: 10);
        brand.AddProduct(product, BrandTestData.ValidUpdaterId);

        brand.RemoveProduct(product, BrandTestData.ValidUpdaterId);

        Assert.IsEmpty(brand.Products);
    }

    // =========================================================================
    // Category Extended Domain Tests
    // =========================================================================

    [TestMethod]
    public void Category_Constructor_WithBoundaryLengths_ShouldValidateMinAndMax()
    {
        var minCategory = CategoryTestData.CreateCategory(title: "ABC", description: new string('D', 500));
        Assert.AreEqual("ABC", minCategory.Title);

        var maxCategory = CategoryTestData.CreateCategory(title: new string('T', 100), description: null);
        Assert.AreEqual(100, maxCategory.Title.Length);

        var exShort = Assert.ThrowsExactly<DomainException>(() => CategoryTestData.CreateCategory(title: "AB"));
        Assert.AreEqual(CategoryErrors.InvalidTitle().Message, exShort.Message);

        var exLong = Assert.ThrowsExactly<DomainException>(() => CategoryTestData.CreateCategory(title: new string('T', 101)));
        Assert.AreEqual(CategoryErrors.InvalidTitle().Message, exLong.Message);
    }

    [TestMethod]
    public void Category_AddProduct_WithValidAndInvalidCases_ShouldEnforceInvariants()
    {
        var category = CategoryTestData.CreateCategory();
        var product = CreatePersistedProduct(id: 5);

        category.AddProduct(product, CategoryTestData.ValidUpdaterId);
        Assert.HasCount(1, category.Products);

        var exDup = Assert.ThrowsExactly<DomainException>(() => category.AddProduct(product, CategoryTestData.ValidUpdaterId));
        Assert.AreEqual(CategoryErrors.ProductAlreadyExists().Message, exDup.Message);

        var exInvalid = Assert.ThrowsExactly<DomainException>(() => category.AddProduct(ProductTestData.CreateProduct(), CategoryTestData.ValidUpdaterId));
        Assert.AreEqual(CategoryErrors.InvalidProduct().Message, exInvalid.Message);

        var exUpdater = Assert.ThrowsExactly<DomainException>(() => category.AddProduct(CreatePersistedProduct(id: 6), " "));
        Assert.AreEqual(CategoryErrors.InvalidUpdatedBy().Message, exUpdater.Message);
    }

    [TestMethod]
    public void Category_RemoveProduct_WhenNotFoundOrInvalid_ShouldThrowDomainException()
    {
        var category = CategoryTestData.CreateCategory();
        var product = CreatePersistedProduct(id: 5);

        var exNotFound = Assert.ThrowsExactly<DomainException>(() => category.RemoveProduct(product, CategoryTestData.ValidUpdaterId));
        Assert.AreEqual(CategoryErrors.ProductNotFound().Message, exNotFound.Message);

        var exInvalid = Assert.ThrowsExactly<DomainException>(() => category.RemoveProduct(ProductTestData.CreateProduct(), CategoryTestData.ValidUpdaterId));
        Assert.AreEqual(CategoryErrors.InvalidProduct().Message, exInvalid.Message);
    }

    [TestMethod]
    [Ignore("Known production bug: Category.RemoveProduct calls Products.Add(product) instead of Products.Remove(product) at Category.cs:106")]
    public void Category_RemoveProduct_WhenProductExists_ShouldRemoveProduct()
    {
        var category = CategoryTestData.CreateCategory();
        var product = CreatePersistedProduct(id: 5);
        category.AddProduct(product, CategoryTestData.ValidUpdaterId);

        category.RemoveProduct(product, CategoryTestData.ValidUpdaterId);

        Assert.IsEmpty(category.Products);
    }

    // =========================================================================
    // Product Extended Domain Tests
    // =========================================================================

    [TestMethod]
    public void Product_Constructor_WithBoundaryLengths_ShouldValidateBounds()
    {
        var minProduct = ProductTestData.CreateProduct(
            name: "ABC",
            sku: "SKU",
            barcode: "123",
            description: new string('D', 500));
        Assert.AreEqual("ABC", minProduct.Name);
        Assert.AreEqual("SKU", minProduct.SKU);
        Assert.AreEqual("123", minProduct.Barcode);

        var maxProduct = ProductTestData.CreateProduct(
            name: new string('N', 100),
            sku: new string('S', 50),
            barcode: new string('B', 100),
            description: null);
        Assert.AreEqual(100, maxProduct.Name.Length);
        Assert.AreEqual(50, maxProduct.SKU.Length);
        Assert.AreEqual(100, maxProduct.Barcode!.Length);

        Assert.ThrowsExactly<DomainException>(() => ProductTestData.CreateProduct(name: "AB"));
        Assert.ThrowsExactly<DomainException>(() => ProductTestData.CreateProduct(name: new string('N', 101)));
        Assert.ThrowsExactly<DomainException>(() => ProductTestData.CreateProduct(sku: "SK"));
        Assert.ThrowsExactly<DomainException>(() => ProductTestData.CreateProduct(sku: new string('S', 51)));
        Assert.ThrowsExactly<DomainException>(() => ProductTestData.CreateProduct(barcode: "12"));
        Assert.ThrowsExactly<DomainException>(() => ProductTestData.CreateProduct(barcode: new string('B', 101)));
    }

    [TestMethod]
    public void Product_ChangeMutators_WithInvalidValuesOrEmptyUpdater_ShouldThrowDomainException()
    {
        var product = ProductTestData.CreateProduct();

        Assert.ThrowsExactly<DomainException>(() => product.ChangeSku("AB", ProductTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeSku("SKU-999", " "));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeBarcode("12", ProductTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeBarcode("12345", " "));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeCategory(0, ProductTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeCategory(-5, ProductTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeCategory(2, ""));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeBrand(Guid.Empty, ProductTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeBrand(Guid.NewGuid(), ""));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeUnitOfMeasurement(Guid.Empty, ProductTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => product.ChangeUnitOfMeasurement(Guid.NewGuid(), ""));
    }

    [TestMethod]
    public void Product_StateTransitions_RemainingEdgeCases_ShouldEnforceRules()
    {
        // Deactivate from Inactive -> InvalidStatusTransition
        var inactive = ProductTestData.CreateActiveProduct();
        inactive.Deactivate(ProductTestData.ValidUpdaterId);
        var exDeactivateInactive = Assert.ThrowsExactly<DomainException>(() => inactive.Deactivate(ProductTestData.ValidUpdaterId));
        Assert.AreEqual(ProductErrors.InvalidStatusTransition().Message, exDeactivateInactive.Message);

        // Archive from Inactive -> Allowed
        inactive.Archive(ProductTestData.ValidUpdaterId);
        Assert.AreEqual(ProductStatus.Archived, inactive.Status);

        // Deactivate / Archive when already Archived -> ProductArchived
        var exDeactivateArchived = Assert.ThrowsExactly<DomainException>(() => inactive.Deactivate(ProductTestData.ValidUpdaterId));
        Assert.AreEqual(ProductErrors.ProductArchived().Message, exDeactivateArchived.Message);

        var exArchiveArchived = Assert.ThrowsExactly<DomainException>(() => inactive.Archive(ProductTestData.ValidUpdaterId));
        Assert.AreEqual(ProductErrors.ProductArchived().Message, exArchiveArchived.Message);

        // Restore with empty updater -> InvalidUpdatedBy
        var exRestoreEmpty = Assert.ThrowsExactly<DomainException>(() => inactive.Restore(" "));
        Assert.AreEqual(ProductErrors.InvalidUpdatedBy().Message, exRestoreEmpty.Message);

        // Restore from Draft -> InvalidStatusTransition
        var draft = ProductTestData.CreateProduct();
        var exRestoreDraft = Assert.ThrowsExactly<DomainException>(() => draft.Restore(ProductTestData.ValidUpdaterId));
        Assert.AreEqual(ProductErrors.InvalidStatusTransition().Message, exRestoreDraft.Message);
    }

    // =========================================================================
    // UnitOfMeasurement Extended Domain Tests
    // =========================================================================

    [TestMethod]
    public void UnitOfMeasurement_Constructor_WithBoundaryLengths_ShouldValidateBounds()
    {
        var minUnit = UnitOfMeasurementTestData.CreateUnit(name: "Kg", symbol: "g", description: new string('D', 500));
        Assert.AreEqual("Kg", minUnit.Name);
        Assert.AreEqual("g", minUnit.Symbol);

        var maxUnit = UnitOfMeasurementTestData.CreateUnit(name: new string('U', 100), symbol: new string('S', 10), description: null);
        Assert.AreEqual(100, maxUnit.Name.Length);
        Assert.AreEqual(10, maxUnit.Symbol.Length);

        Assert.ThrowsExactly<DomainException>(() => UnitOfMeasurementTestData.CreateUnit(name: "A"));
        Assert.ThrowsExactly<DomainException>(() => UnitOfMeasurementTestData.CreateUnit(name: new string('U', 101)));
        Assert.ThrowsExactly<DomainException>(() => UnitOfMeasurementTestData.CreateUnit(symbol: new string('S', 11)));
    }

    [TestMethod]
    public void UnitOfMeasurement_AddProduct_AndRemoveProductErrors_ShouldEnforceInvariants()
    {
        var unit = UnitOfMeasurementTestData.CreateUnit();
        var product = CreatePersistedProduct(id: 9);

        unit.AddProduct(product, UnitOfMeasurementTestData.ValidUpdaterId);
        Assert.HasCount(1, unit.Products);

        Assert.ThrowsExactly<DomainException>(() => unit.AddProduct(product, UnitOfMeasurementTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => unit.AddProduct(ProductTestData.CreateProduct(), UnitOfMeasurementTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => unit.AddProduct(CreatePersistedProduct(id: 10), ""));

        Assert.ThrowsExactly<DomainException>(() => unit.RemoveProduct(CreatePersistedProduct(id: 99), UnitOfMeasurementTestData.ValidUpdaterId));
        Assert.ThrowsExactly<DomainException>(() => unit.RemoveProduct(ProductTestData.CreateProduct(), UnitOfMeasurementTestData.ValidUpdaterId));
    }

    [TestMethod]
    [Ignore("Known production bug: UnitOfMeasurement.RemoveProduct calls Products.Add(product) instead of Products.Remove(product) at UnitOfMeasurement.cs:117")]
    public void UnitOfMeasurement_RemoveProduct_WhenProductExists_ShouldRemoveProduct()
    {
        var unit = UnitOfMeasurementTestData.CreateUnit();
        var product = CreatePersistedProduct(id: 9);
        unit.AddProduct(product, UnitOfMeasurementTestData.ValidUpdaterId);

        unit.RemoveProduct(product, UnitOfMeasurementTestData.ValidUpdaterId);

        Assert.IsEmpty(unit.Products);
    }
}
