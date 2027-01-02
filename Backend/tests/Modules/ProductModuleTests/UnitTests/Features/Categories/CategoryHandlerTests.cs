using System.Reflection;
using Ardalis.Result;
using Moq;
using ProductModule.Application.DTOs.CategoryDTOs.Requests;
using ProductModule.Application.Features.CategoryFeatures.Commands.ActivateCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.AddProductToCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.CreateCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.DeactivateCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.RemoveCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.RemoveProductToCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.UpdateCategoryInfo;
using ProductModule.Application.Features.CategoryFeatures.Queries.GetAllCategories;
using ProductModule.Application.Features.CategoryFeatures.Queries.GetCategoryById;
using ProductModule.Application.Features.CategoryFeatures.Queries.GetCategoryByTitle;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;
using ProductModuleTests.Data;

namespace ProductModuleTests.UnitTests.Features.Categories;

[TestClass]
public class CategoryHandlerTests
{
    private Mock<ICategoryRepository> _categoryRepo = null!;
    private Mock<ICategoryCommandRepository> _categoryCmdRepo = null!;
    private Mock<IProductRepository> _productRepo = null!;
    private Mock<ICommitChanges> _commitChanges = null!;

    [TestInitialize]
    public void Setup()
    {
        _categoryRepo = new Mock<ICategoryRepository>();
        _categoryCmdRepo = new Mock<ICategoryCommandRepository>();
        _productRepo = new Mock<IProductRepository>();
        _commitChanges = new Mock<ICommitChanges>();
    }

    private static Product CreatePersistedProduct(int id = 1)
    {
        var product = ProductTestData.CreateProduct();
        typeof(Product).GetProperty(nameof(Product.Id), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(product, id);
        return product;
    }

    [TestMethod]
    public async Task CreateCategoryHandler_ValidRequest_ShouldAddSaveAndReturnSuccess()
    {
        using var cts = new CancellationTokenSource();
        var handler = new CreateCategoryHandler(_commitChanges.Object, _categoryCmdRepo.Object);
        var command = new CreateCategoryCommand(CategoryTestData.ValidCreatorId, new CreateCategoryRequest("Hardware", "PC Parts"));

        var result = await handler.Handle(command, cts.Token);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual("Hardware", result.Value.Title);
        Assert.AreEqual(CategoryStatus.Inactive.ToString(), result.Value.Status);
        _categoryCmdRepo.Verify(r => r.AddAsync(It.Is<Category>(c => c.Title == "Hardware"), cts.Token), Times.Once);
        _commitChanges.Verify(c => c.SaveChangesAsync(cts.Token), Times.Once);
    }

    [TestMethod]
    public async Task UpdateCategoryInfoHandler_FoundAndNotFound_ShouldBehaveCorrectly()
    {
        var category = CategoryTestData.CreateCategory();
        _categoryRepo.Setup(r => r.FindCategoryById(1, It.IsAny<CancellationToken>())).ReturnsAsync(category);
        var handler = new UpdateCategoryInfoHandler(_commitChanges.Object, _categoryRepo.Object);

        var updated = await handler.Handle(
            new UpdateCategoryInfoCommand(1, CategoryTestData.ValidUpdaterId, new UpdateCategoryInfoRequest("Software", "Apps")),
            CancellationToken.None);

        Assert.IsTrue(updated.IsSuccess);
        Assert.AreEqual("Software", updated.Value.Title);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        var missing = await handler.Handle(
            new UpdateCategoryInfoCommand(999, CategoryTestData.ValidUpdaterId, new UpdateCategoryInfoRequest("Software", null)),
            CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missing.Status);
    }

    [TestMethod]
    public async Task ActivateCategoryHandler_InactiveActiveAndNotFound_ShouldBehaveCorrectly()
    {
        var handler = new ActivateCategoryHandler(_commitChanges.Object, _categoryRepo.Object);

        var inactive = CategoryTestData.CreateCategory();
        _categoryRepo.Setup(r => r.FindCategoryById(1, It.IsAny<CancellationToken>())).ReturnsAsync(inactive);
        var res1 = await handler.Handle(new ActivateCategoryCommand(1, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.IsTrue(res1.IsSuccess);
        Assert.AreEqual(CategoryStatus.Active, inactive.Status);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        // Already active -> idempotent, no extra save
        var res2 = await handler.Handle(new ActivateCategoryCommand(1, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.IsTrue(res2.IsSuccess);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        // Not found
        var res3 = await handler.Handle(new ActivateCategoryCommand(99, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, res3.Status);
    }

    [TestMethod]
    public async Task DeactivateCategoryHandler_ActiveInactiveAndNotFound_ShouldBehaveCorrectly()
    {
        var handler = new DeactivateCategoryHandler(_commitChanges.Object, _categoryRepo.Object);

        var active = CategoryTestData.CreateActiveCategory();
        _categoryRepo.Setup(r => r.FindCategoryById(1, It.IsAny<CancellationToken>())).ReturnsAsync(active);
        var res1 = await handler.Handle(new DeactivateCategoryCommand(1, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.IsTrue(res1.IsSuccess);
        Assert.AreEqual(CategoryStatus.Inactive, active.Status);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        // Already inactive -> idempotent
        var res2 = await handler.Handle(new DeactivateCategoryCommand(1, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.IsTrue(res2.IsSuccess);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        var res3 = await handler.Handle(new DeactivateCategoryCommand(99, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, res3.Status);
    }

    [TestMethod]
    public async Task RemoveCategoryHandler_InactiveActiveAndNotFound_ShouldEnforceBusinessRules()
    {
        var handler = new RemoveCategoryHandler(_categoryRepo.Object, _categoryCmdRepo.Object, _commitChanges.Object);

        var active = CategoryTestData.CreateActiveCategory();
        _categoryRepo.Setup(r => r.FindCategoryById(1, It.IsAny<CancellationToken>())).ReturnsAsync(active);
        var conflict = await handler.Handle(new RemoveCategoryCommand(1), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Conflict, conflict.Status);
        _categoryCmdRepo.Verify(r => r.Remove(It.IsAny<Category>()), Times.Never);

        var inactive = CategoryTestData.CreateCategory();
        _categoryRepo.Setup(r => r.FindCategoryById(2, It.IsAny<CancellationToken>())).ReturnsAsync(inactive);
        var removed = await handler.Handle(new RemoveCategoryCommand(2), CancellationToken.None);
        Assert.IsTrue(removed.IsSuccess);
        _categoryCmdRepo.Verify(r => r.Remove(inactive), Times.Once);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        var notFound = await handler.Handle(new RemoveCategoryCommand(99), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, notFound.Status);
    }

    [TestMethod]
    public async Task AddAndRemoveProductToCategoryHandlers_ShouldValidateExistenceAndCommit()
    {
        var category = CategoryTestData.CreateCategory();
        var product = CreatePersistedProduct(7);
        _productRepo.Setup(r => r.FindProductByIdAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _categoryRepo.Setup(r => r.FindCategoryById(1, It.IsAny<CancellationToken>())).ReturnsAsync(category);

        var addHandler = new AddProductToCategoryHandler(_categoryRepo.Object, _productRepo.Object, _commitChanges.Object);
        var addResult = await addHandler.Handle(new AddProductToCategoryCommand(7, 1, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.IsTrue(addResult.IsSuccess);
        Assert.HasCount(1, category.Products);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        var addMissingProduct = await addHandler.Handle(new AddProductToCategoryCommand(999, 1, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, addMissingProduct.Status);

        var addMissingCategory = await addHandler.Handle(new AddProductToCategoryCommand(7, 999, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, addMissingCategory.Status);

        var removeHandler = new RemoveProductToCategoryHandler(_categoryRepo.Object, _productRepo.Object, _commitChanges.Object);
        var removeMissingProduct = await removeHandler.Handle(new RemoveProductToCategoryCommand(999, 1, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, removeMissingProduct.Status);

        var removeMissingCategory = await removeHandler.Handle(new RemoveProductToCategoryCommand(7, 999, CategoryTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, removeMissingCategory.Status);
    }

    [TestMethod]
    public async Task CategoryQueryHandlers_ShouldReturnExpectedResults()
    {
        var cat1 = CategoryTestData.CreateCategory("Electronics");
        var cat2 = CategoryTestData.CreateCategory("Furniture");
        _categoryRepo.Setup(r => r.CategoriesAsync(It.IsAny<CancellationToken>())).ReturnsAsync([cat1, cat2]);
        _categoryRepo.Setup(r => r.FindCategoryById(1, It.IsAny<CancellationToken>())).ReturnsAsync(cat1);
        _categoryRepo.Setup(r => r.FindCategoryByTitle("Electronics", It.IsAny<CancellationToken>())).ReturnsAsync(cat1);

        var allResult = await new GetAllCategoriesHandler(_categoryRepo.Object).Handle(new GetAllCategoriesQuery(), CancellationToken.None);
        Assert.IsTrue(allResult.IsSuccess);
        Assert.HasCount(2, allResult.Value);

        var byId = await new GetCategoryByIdHandler(_categoryRepo.Object).Handle(new GetCategoryByIdQuery(1), CancellationToken.None);
        Assert.IsTrue(byId.IsSuccess);
        Assert.AreEqual("Electronics", byId.Value.Title);

        var byIdMissing = await new GetCategoryByIdHandler(_categoryRepo.Object).Handle(new GetCategoryByIdQuery(404), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, byIdMissing.Status);

        var byTitle = await new GetCategoryByTitleHandler(_categoryRepo.Object).Handle(new GetCategoryByTitleQuery("Electronics"), CancellationToken.None);
        Assert.IsTrue(byTitle.IsSuccess);
        Assert.AreEqual("Electronics", byTitle.Value.Title);

        var byTitleMissing = await new GetCategoryByTitleHandler(_categoryRepo.Object).Handle(new GetCategoryByTitleQuery("Missing"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, byTitleMissing.Status);
    }
}
