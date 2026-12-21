using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;

using static ProductModuleTests.Data.BrandTestData;

namespace ProductModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class BrandEntityTests
{
    // -----------------------------------------
    // Constructor Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldCreateBrand_WhenParametersAreValid()
    {
        var brand = CreateBrand();

        Assert.AreNotEqual(Guid.Empty, brand.Id);
        Assert.AreEqual(ValidName, brand.Name);
        Assert.AreEqual(ValidDescription, brand.Description);
        Assert.AreEqual(ValidLogoUrl, brand.LogoUrl);
        Assert.AreEqual(ValidCreatorId, brand.CreatedBy);
        Assert.AreEqual(BrandStatus.Inactive, brand.Status);
        Assert.IsNull(brand.UpdatedAt);
        Assert.IsNull(brand.UpdatedById);
    }

    [TestMethod]
    public void Constructor_ShouldSetCreatedAtInUtc()
    {
        DateTime before = DateTime.UtcNow;

        var brand = CreateBrand();

        DateTime after = DateTime.UtcNow;

        Assert.IsTrue(brand.CreatedAt >= before && brand.CreatedAt <= after);
        Assert.AreEqual(DateTimeKind.Utc, brand.CreatedAt.Kind);
    }

    [TestMethod]
    public void Constructor_ShouldTrimValues()
    {
        var brand = CreateBrand(
            "  Dell  ",
            "  Computer manufacturer  ",
            "  https://example.com/logo.png  ");

        Assert.AreEqual(ValidName, brand.Name);
        Assert.AreEqual(ValidDescription, brand.Description);
        Assert.AreEqual(ValidLogoUrl, brand.LogoUrl);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptNullOptionalValues()
    {
        var brand = CreateBrand(description: null, logoUrl: null);

        Assert.IsNull(brand.Description);
        Assert.IsNull(brand.LogoUrl);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_ShouldThrow_WhenNameIsBlank(string name)
    {
        Assert.Throws<DomainException>(() => CreateBrand(name: name));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenNameIsTooLong()
    {
        var name = new string('a', 101);

        Assert.Throws<DomainException>(() => CreateBrand(name: name));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenDescriptionIsTooLong()
    {
        var description = new string('a', 501);

        Assert.Throws<DomainException>(() => CreateBrand(description: description));
    }

    [TestMethod]
    [DataRow("not-a-url")]
    [DataRow("ftp://example.com/logo.png")]
    public void Constructor_ShouldThrow_WhenLogoUrlIsInvalid(string logoUrl)
    {
        Assert.Throws<DomainException>(() => CreateBrand(logoUrl: logoUrl));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenCreatorIdIsEmpty()
    {
        Assert.Throws<DomainException>(() => CreateBrand(createdById: string.Empty));
    }

    // -----------------------------------------
    // Update Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateDetails_ShouldUpdateAndTrimValues()
    {
        var brand = CreateBrand();

        brand.UpdateDetails("  HP  ", "  Printers  ", null, ValidUpdaterId);

        Assert.AreEqual("HP", brand.Name);
        Assert.AreEqual("Printers", brand.Description);
        Assert.IsNull(brand.LogoUrl);
        Assert.AreEqual(ValidUpdaterId, brand.UpdatedById);
        Assert.IsNotNull(brand.UpdatedAt);
    }

    [TestMethod]
    public void UpdateDetails_ShouldPreserveOldValues_WhenLogoUrlIsInvalid()
    {
        var brand = CreateBrand();

        Assert.Throws<DomainException>(() =>
            brand.UpdateDetails("HP", null, "not-a-url", ValidUpdaterId));

        Assert.AreEqual(ValidName, brand.Name);
        Assert.AreEqual(ValidDescription, brand.Description);
        Assert.AreEqual(ValidLogoUrl, brand.LogoUrl);
        Assert.IsNull(brand.UpdatedAt);
    }

    [TestMethod]
    public void UpdateDetails_ShouldThrow_WhenUpdaterIdIsEmpty()
    {
        var brand = CreateBrand();

        Assert.Throws<DomainException>(() =>
            brand.UpdateDetails("HP", null, null, string.Empty));
    }

    // -----------------------------------------
    // Status Tests
    // -----------------------------------------

    [TestMethod]
    public void Activate_ShouldActivateInactiveBrand()
    {
        var brand = CreateActiveBrand();

        Assert.AreEqual(BrandStatus.Active, brand.Status);
        Assert.AreEqual(ValidUpdaterId, brand.UpdatedById);
    }

    [TestMethod]
    public void Activate_ShouldThrow_WhenAlreadyActive()
    {
        var brand = CreateActiveBrand();

        Assert.Throws<DomainException>(() => brand.Activate(ValidUpdaterId));
    }

    [TestMethod]
    public void Deactivate_ShouldDeactivateActiveBrand()
    {
        var brand = CreateActiveBrand();

        brand.Deactivate(ValidUpdaterId);

        Assert.AreEqual(BrandStatus.Inactive, brand.Status);
    }

    [TestMethod]
    public void Deactivate_ShouldThrow_WhenAlreadyInactive()
    {
        var brand = CreateBrand();

        Assert.Throws<DomainException>(() => brand.Deactivate(ValidUpdaterId));
    }
}