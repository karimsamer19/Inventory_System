using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;
using ProductModule.Domain.Validations;

using static ProductModuleTests.Data.CategoryTestData;

namespace ProductModuleTests.UnitTests.Domain.Entities;

[TestClass]
public class CategoryEntityTests
{
    // -----------------------------------------
    // Constructor Tests
    // -----------------------------------------

    [TestMethod]
    public void Constructor_ShouldCreateCategory_WhenParametersAreValid()
    {
        var category = CreateCategory();

        Assert.AreEqual(ValidTitle, category.Title);
        Assert.AreEqual(ValidDescription, category.Description);
        Assert.AreEqual(ValidCreatorId, category.CreatedById);
        Assert.AreEqual(CategoryStatus.Inactive, category.Status);
        Assert.IsNull(category.UpdatedAt);
        Assert.IsNull(category.UpdatedById);
    }

    [TestMethod]
    public void Constructor_ShouldSetCreatedAtInUtc()
    {
        DateTime before = DateTime.UtcNow;

        var category = CreateCategory();

        DateTime after = DateTime.UtcNow;

        Assert.IsTrue(category.CreatedAt >= before && category.CreatedAt <= after);
        Assert.AreEqual(DateTimeKind.Utc, category.CreatedAt.Kind);
    }

    [TestMethod]
    public void Constructor_ShouldTrimValues()
    {
        var category = CreateCategory("  Electronics  ", "  Electronic devices  ");

        Assert.AreEqual(ValidTitle, category.Title);
        Assert.AreEqual(ValidDescription, category.Description);
    }

    [TestMethod]
    public void Constructor_ShouldAcceptNullDescription()
    {
        var category = CreateCategory(description: null);

        Assert.IsNull(category.Description);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("ab")]
    [DataRow("  ab  ")]
    public void Constructor_ShouldThrow_WhenTitleIsInvalid(string title)
    {
        Assert.Throws<DomainException>(() => CreateCategory(title: title));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenTitleIsTooLong()
    {
        var title = new string('a', CategoryValidator.TitleMaxLength + 1);

        Assert.Throws<DomainException>(() => CreateCategory(title: title));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenDescriptionIsTooLong()
    {
        var description = new string('a', CategoryValidator.DescriptionMaxLength + 1);

        Assert.Throws<DomainException>(() => CreateCategory(description: description));
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenCreatorIdIsEmpty()
    {
        Assert.Throws<DomainException>(() => CreateCategory(createdById: string.Empty));
    }

    // -----------------------------------------
    // Update Tests
    // -----------------------------------------

    [TestMethod]
    public void UpdateDetails_ShouldUpdateAndTrimValues()
    {
        var category = CreateCategory();

        category.UpdateDetails("  Laptops  ", "  All laptops  ", ValidUpdaterId);

        Assert.AreEqual("Laptops", category.Title);
        Assert.AreEqual("All laptops", category.Description);
        Assert.AreEqual(ValidUpdaterId, category.UpdatedById);
        Assert.IsNotNull(category.UpdatedAt);
    }

    [TestMethod]
    public void UpdateDetails_ShouldPreserveOldValues_WhenTitleIsInvalid()
    {
        var category = CreateCategory();

        Assert.Throws<DomainException>(() =>
            category.UpdateDetails("ab", "New description", ValidUpdaterId));

        Assert.AreEqual(ValidTitle, category.Title);
        Assert.AreEqual(ValidDescription, category.Description);
        Assert.IsNull(category.UpdatedAt);
    }

    [TestMethod]
    public void UpdateDetails_ShouldThrow_WhenUpdaterIdIsEmpty()
    {
        var category = CreateCategory();

        Assert.Throws<DomainException>(() =>
            category.UpdateDetails("Laptops", null, string.Empty));
    }

    // -----------------------------------------
    // Status Tests
    // -----------------------------------------

    [TestMethod]
    public void Activate_ShouldActivateInactiveCategory()
    {
        var category = CreateActiveCategory();

        Assert.AreEqual(CategoryStatus.Active, category.Status);
        Assert.AreEqual(ValidUpdaterId, category.UpdatedById);
        Assert.IsNotNull(category.UpdatedAt);
    }

    [TestMethod]
    public void Activate_ShouldThrow_WhenAlreadyActive()
    {
        var category = CreateActiveCategory();

        Assert.Throws<DomainException>(() => category.Activate(ValidUpdaterId));
    }

    [TestMethod]
    public void Deactivate_ShouldDeactivateActiveCategory()
    {
        var category = CreateActiveCategory();

        category.Deactivate(ValidUpdaterId);

        Assert.AreEqual(CategoryStatus.Inactive, category.Status);
    }

    [TestMethod]
    public void Deactivate_ShouldThrow_WhenAlreadyInactive()
    {
        var category = CreateCategory();

        Assert.Throws<DomainException>(() => category.Deactivate(ValidUpdaterId));
    }

    [TestMethod]
    public void Activate_ShouldThrow_WhenUpdaterIdIsEmpty()
    {
        var category = CreateCategory();

        Assert.Throws<DomainException>(() => category.Activate(string.Empty));
        Assert.AreEqual(CategoryStatus.Inactive, category.Status);
    }
}
