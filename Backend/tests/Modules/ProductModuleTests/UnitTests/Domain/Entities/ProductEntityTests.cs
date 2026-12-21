
using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;
using ProductModule.Domain.Validations;
using static ProductModuleTests.Data.ProductTestData;
namespace ProductModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class TestProductEntity
{
    // -----------------------------------------
    // Constructor Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldCreateProduct_WhenParametersAreValid()
    {
        var product = CreateProduct(brandId: ValidBrandId);

        Assert.AreEqual(ValidName, product.Name);
        Assert.AreEqual(ValidDescription, product.Description);
        Assert.AreEqual(ValidSku, product.SKU);
        Assert.AreEqual(ValidBarcode, product.Barcode);
        Assert.AreEqual(ValidBrandId, product.BrandId);
        Assert.AreEqual(ValidCategoryId, product.CategoryId);
        Assert.AreEqual(ValidUnitId, product.UnitOfMeasurementId);
        Assert.AreEqual(ValidCreatorId, product.CreatedById);
        Assert.AreEqual(ProductStatus.Draft, product.Status);
        Assert.IsNull(product.UpdatedAt);
        Assert.IsNull(product.UpdatedById);
    }

    [TestMethod]
    public void Constructor_ShouldSetCreatedAtInUtc()
    {
        DateTime before = DateTime.UtcNow;

        var product = CreateProduct();

        DateTime after = DateTime.UtcNow;

        Assert.IsTrue(product.CreatedAt >= before && product.CreatedAt <= after);
        Assert.AreEqual(DateTimeKind.Utc, product.CreatedAt.Kind);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptNullOptionalValues()
    {
        var product = CreateProduct(description: null, barcode: null, brandId: null);

        Assert.IsNull(product.Description);
        Assert.IsNull(product.Barcode);
        Assert.IsNull(product.BrandId);
    }

    [TestMethod]
    public void Constructor_ShouldTrimStringValues()
    {
        var product = CreateProduct(
            name: "  Laptop  ",
            description: "  Business laptop  ",
            sku: "  SKU-001  ",
            barcode: "  6221234567890  ");

        Assert.AreEqual(ValidName, product.Name);
        Assert.AreEqual(ValidDescription, product.Description);
        Assert.AreEqual(ValidSku, product.SKU);
        Assert.AreEqual(ValidBarcode, product.Barcode);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_ShouldThrow_WhenNameIsBlank(string name)
    {
        Assert.Throws<DomainException>(() => CreateProduct(name: name));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenNameIsTooLong()
    {
        var name = new string('a', ProductValidator.NameMaxLength + 1);

        Assert.Throws<DomainException>(() => CreateProduct(name: name));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenDescriptionIsTooLong()
    {
        var description = new string('a', ProductValidator.DescriptionMaxLength + 1);

        Assert.Throws<DomainException>(() => CreateProduct(description: description));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_ShouldThrow_WhenSkuIsBlank(string sku)
    {
        Assert.Throws<DomainException>(() => CreateProduct(sku: sku));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenSkuIsTooLong()
    {
        var sku = new string('a', ProductValidator.SkuMaxLength + 1);

        Assert.Throws<DomainException>(() => CreateProduct(sku: sku));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenBarcodeIsTooLong()
    {
        var barcode = new string('1', ProductValidator.BarcodeMaxLength + 1);

        Assert.Throws<DomainException>(() => CreateProduct(barcode: barcode));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void Constructor_ShouldThrow_WhenCategoryIdIsInvalid(int categoryId)
    {
        Assert.Throws<DomainException>(() => CreateProduct(categoryId: categoryId));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenBrandIdIsEmpty()
    {
        Assert.Throws<DomainException>(() => CreateProduct(brandId: Guid.Empty));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenUnitIdIsEmpty()
    {
        Assert.Throws<DomainException>(() => CreateProduct(unitId: Guid.Empty));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenCreatorIdIsEmpty()
    {
        Assert.Throws<DomainException>(() => CreateProduct(createdById: string.Empty));
    }

    // -----------------------------------------
    // Update Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateDetails_ShouldUpdateAndTrimValues()
    {
        var product = CreateProduct();

        product.UpdateDetails("  Phone  ", "  Smart phone  ", ValidUpdaterId);

        Assert.AreEqual("Phone", product.Name);
        Assert.AreEqual("Smart phone", product.Description);
        Assert.AreEqual(ValidUpdaterId, product.UpdatedById);
        Assert.IsNotNull(product.UpdatedAt);
    }

    [TestMethod]
    public void UpdateDetails_ShouldPreserveOldValues_WhenNameIsInvalid()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.UpdateDetails("", "New description", ValidUpdaterId));

        Assert.AreEqual(ValidName, product.Name);
        Assert.AreEqual(ValidDescription, product.Description);
        Assert.IsNull(product.UpdatedAt);
    }

    [TestMethod]
    public void UpdateDetails_ShouldThrow_WhenUpdaterIdIsEmpty()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.UpdateDetails("Phone", null, string.Empty));
    }

    [TestMethod]
    public void ChangeSku_ShouldUpdateSku()
    {
        var product = CreateProduct();

        product.ChangeSku("  SKU-002  ", ValidUpdaterId);

        Assert.AreEqual("SKU-002", product.SKU);
    }

    [TestMethod]
    public void ChangeBarcode_ShouldAllowRemovingBarcode()
    {
        var product = CreateProduct();

        product.ChangeBarcode(null, ValidUpdaterId);

        Assert.IsNull(product.Barcode);
    }

    [TestMethod]
    public void ChangeCategory_ShouldUpdateCategoryId()
    {
        var product = CreateProduct();

        product.ChangeCategory(2, ValidUpdaterId);

        Assert.AreEqual(2, product.CategoryId);
    }

    [TestMethod]
    public void ChangeBrand_ShouldUpdateAndRemoveBrand()
    {
        var product = CreateProduct();

        product.ChangeBrand(ValidBrandId, ValidUpdaterId);
        Assert.AreEqual(ValidBrandId, product.BrandId);

        product.ChangeBrand(null, ValidUpdaterId);
        Assert.IsNull(product.BrandId);
    }

    [TestMethod]
    public void ChangeUnitOfMeasurement_ShouldUpdateUnitId()
    {
        var product = CreateProduct();
        var newUnitId = Guid.NewGuid();

        product.ChangeUnitOfMeasurement(newUnitId, ValidUpdaterId);

        Assert.AreEqual(newUnitId, product.UnitOfMeasurementId);
    }

    // -----------------------------------------
    // Status Tests
    // -----------------------------------------

    [TestMethod]
    public void Activate_ShouldActivateDraftProduct()
    {
        var product = CreateActiveProduct();

        Assert.AreEqual(ProductStatus.Active, product.Status);
        Assert.AreEqual(ValidUpdaterId, product.UpdatedById);
    }

    [TestMethod]
    public void Activate_ShouldReactivateInactiveProduct()
    {
        var product = CreateActiveProduct();
        product.Deactivate(ValidUpdaterId);

        product.Activate(ValidUpdaterId);

        Assert.AreEqual(ProductStatus.Active, product.Status);
    }

    [TestMethod]
    public void Activate_ShouldThrow_WhenAlreadyActive()
    {
        var product = CreateActiveProduct();

        Assert.Throws<DomainException>(() => product.Activate(ValidUpdaterId));
    }

    [TestMethod]
    public void Deactivate_ShouldDeactivateActiveProduct()
    {
        var product = CreateActiveProduct();

        product.Deactivate(ValidUpdaterId);

        Assert.AreEqual(ProductStatus.Inactive, product.Status);
    }

    [TestMethod]
    public void Deactivate_ShouldThrow_WhenProductIsDraft()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() => product.Deactivate(ValidUpdaterId));
        Assert.AreEqual(ProductStatus.Draft, product.Status);
    }

    [TestMethod]
    public void Archive_ShouldArchiveDraftProduct()
    {
        var product = CreateArchivedProduct();

        Assert.AreEqual(ProductStatus.Archived, product.Status);
    }

    [TestMethod]
    public void Archive_ShouldThrow_WhenProductIsActive()
    {
        var product = CreateActiveProduct();

        Assert.Throws<DomainException>(() => product.Archive(ValidUpdaterId));
        Assert.AreEqual(ProductStatus.Active, product.Status);
    }

    [TestMethod]
    public void ArchivedProduct_ShouldRejectModifications()
    {
        var product = CreateArchivedProduct();

        Assert.Throws<DomainException>(() =>
            product.UpdateDetails("Phone", null, ValidUpdaterId));
        Assert.Throws<DomainException>(() => product.ChangeSku("SKU-002", ValidUpdaterId));
        Assert.Throws<DomainException>(() => product.ChangeBarcode(null, ValidUpdaterId));
        Assert.Throws<DomainException>(() => product.ChangeCategory(2, ValidUpdaterId));
        Assert.Throws<DomainException>(() => product.ChangeBrand(null, ValidUpdaterId));
        Assert.Throws<DomainException>(() =>
            product.ChangeUnitOfMeasurement(Guid.NewGuid(), ValidUpdaterId));
        Assert.Throws<DomainException>(() => product.Activate(ValidUpdaterId));
    }
    [TestMethod]
    public void Restore_ShouldReturnArchivedProductToDraft()
    {
        var product = CreateArchivedProduct();

        product.Restore(ValidUpdaterId);

        Assert.AreEqual(ProductStatus.Draft, product.Status);
    }

    [TestMethod]
    public void Restore_ShouldThrow_WhenProductIsNotArchived()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() => product.Restore(ValidUpdaterId));
    }
}