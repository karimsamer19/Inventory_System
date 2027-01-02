using System.Reflection;
using Ardalis.Result;
using Moq;
using ProductModule.Application.DTOs.ProductDTOs.Requests;
using ProductModule.Application.Features.ProductFeatures.Commands.ActivateProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.ArchiveProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductBarcode;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductBrand;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductCategory;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductSku;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductUnitOfMeasurement;
using ProductModule.Application.Features.ProductFeatures.Commands.CreateProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.DeactivateProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.RemoveProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.RestoreProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.UpdateProductInfo;
using ProductModule.Application.Features.ProductFeatures.Queries.GetAllProducts;
using ProductModule.Application.Features.ProductFeatures.Queries.GetProductById;
using ProductModule.Application.Features.ProductFeatures.Queries.GetProductByName;
using ProductModule.Application.Features.ProductFeatures.Queries.GetProductBySku;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;
using ProductModule.Domain.Errors;
using ProductModuleTests.Data;

namespace ProductModuleTests.UnitTests.Features.Products;

[TestClass]
public class ProductHandlerTests
{
    private Mock<IProductRepository> _productRepo = null!;
    private Mock<IProductCommandRepository> _productCmdRepo = null!;
    private Mock<ICategoryRepository> _categoryRepo = null!;
    private Mock<IBrandRepository> _brandRepo = null!;
    private Mock<IUnitOfMeasurementRepository> _unitRepo = null!;
    private Mock<ICommitChanges> _commitChanges = null!;

    [TestInitialize]
    public void Setup()
    {
        _productRepo = new Mock<IProductRepository>();
        _productCmdRepo = new Mock<IProductCommandRepository>();
        _categoryRepo = new Mock<ICategoryRepository>();
        _brandRepo = new Mock<IBrandRepository>();
        _unitRepo = new Mock<IUnitOfMeasurementRepository>();
        _commitChanges = new Mock<ICommitChanges>();
    }

    private static Product WithId(Product p, int id)
    {
        typeof(Product).GetProperty(nameof(Product.Id), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(p, id);
        return p;
    }

    [TestMethod]
    public async Task CreateProductHandler_ValidRequest_ShouldPersistAndReturnMappedResponse()
    {
        var category = CategoryTestData.CreateCategory("Electronics");
        var brand = BrandTestData.CreateBrand("Dell");
        var unit = UnitOfMeasurementTestData.CreateUnit("Piece", "pcs");

        _categoryRepo.Setup(r => r.FindCategoryById(1, It.IsAny<CancellationToken>())).ReturnsAsync(category);
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        _unitRepo.Setup(r => r.FindByIdAsync(unit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(unit);
        _productRepo.Setup(r => r.FindProductBySku("SKU-100", It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        var handler = new CreateProductHandler(
            _commitChanges.Object, _productCmdRepo.Object, _productRepo.Object,
            _categoryRepo.Object, _brandRepo.Object, _unitRepo.Object);

        var request = new CreateProductRequest("Laptop", "Pro laptop", "SKU-100", "1234567890", brand.Id, 1, unit.Id);
        var result = await handler.Handle(new CreateProductCommand(ProductTestData.ValidCreatorId, request), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual("Laptop", result.Value.Name);
        Assert.AreEqual("Electronics", result.Value.CategoryName);
        Assert.AreEqual("Dell", result.Value.BrandName);
        Assert.AreEqual("Piece", result.Value.UnitName);
        _productCmdRepo.Verify(r => r.AddAsync(It.Is<Product>(p => p.SKU == "SKU-100"), It.IsAny<CancellationToken>()), Times.Once);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task CreateProductHandler_WhenRelatedEntityMissingOrSkuDuplicate_ShouldReturnErrorWithoutSaving()
    {
        var category = CategoryTestData.CreateCategory();
        var brand = BrandTestData.CreateBrand();
        var unit = UnitOfMeasurementTestData.CreateUnit();
        var handler = new CreateProductHandler(
            _commitChanges.Object, _productCmdRepo.Object, _productRepo.Object,
            _categoryRepo.Object, _brandRepo.Object, _unitRepo.Object);

        // Missing category
        var r1 = await handler.Handle(new CreateProductCommand("u1", new CreateProductRequest("Laptop", null, "SKU-1", null, brand.Id, 1, unit.Id)), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, r1.Status);

        // Missing brand
        _categoryRepo.Setup(r => r.FindCategoryById(1, It.IsAny<CancellationToken>())).ReturnsAsync(category);
        var r2 = await handler.Handle(new CreateProductCommand("u1", new CreateProductRequest("Laptop", null, "SKU-1", null, brand.Id, 1, unit.Id)), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, r2.Status);

        // Missing unit
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var r3 = await handler.Handle(new CreateProductCommand("u1", new CreateProductRequest("Laptop", null, "SKU-1", null, brand.Id, 1, unit.Id)), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, r3.Status);

        // Duplicate SKU
        _unitRepo.Setup(r => r.FindByIdAsync(unit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(unit);
        _productRepo.Setup(r => r.FindProductBySku("SKU-1", It.IsAny<CancellationToken>())).ReturnsAsync(ProductTestData.CreateProduct(sku: "SKU-1"));
        var r4 = await handler.Handle(new CreateProductCommand("u1", new CreateProductRequest("Laptop", null, "SKU-1", null, brand.Id, 1, unit.Id)), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Conflict, r4.Status);

        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateProductInfoHandler_FoundNotFoundAndArchived_ShouldBehaveCorrectly()
    {
        var handler = new UpdateProductInfoHandler(_commitChanges.Object, _productRepo.Object);

        var product = ProductTestData.CreateProduct();
        _productRepo.Setup(r => r.FindProductByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        var ok = await handler.Handle(new UpdateProductInfoCommand(1, "u2", new UpdateProductInfoRequest("New Name", "New Desc")), CancellationToken.None);
        Assert.IsTrue(ok.IsSuccess);
        Assert.AreEqual("New Name", product.Name);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        var missing = await handler.Handle(new UpdateProductInfoCommand(404, "u2", new UpdateProductInfoRequest("New Name", null)), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missing.Status);

        var archived = ProductTestData.CreateArchivedProduct();
        _productRepo.Setup(r => r.FindProductByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(archived);
        await Assert.ThrowsExactlyAsync<DomainException>(() =>
            handler.Handle(new UpdateProductInfoCommand(2, "u2", new UpdateProductInfoRequest("New Name", null)), CancellationToken.None).AsTask());
    }

    [TestMethod]
    public async Task ChangeProductSkuHandler_UniqueDuplicateSameProductAndNotFound_ShouldBehaveCorrectly()
    {
        var handler = new ChangeProductSkuHandler(_commitChanges.Object, _productRepo.Object);
        var p1 = WithId(ProductTestData.CreateProduct(sku: "SKU-001"), 1);
        var p2 = WithId(ProductTestData.CreateProduct(sku: "SKU-002"), 2);

        _productRepo.Setup(r => r.FindProductByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(p1);
        _productRepo.Setup(r => r.FindProductBySku("SKU-002", It.IsAny<CancellationToken>())).ReturnsAsync(p2);
        _productRepo.Setup(r => r.FindProductBySku("SKU-001", It.IsAny<CancellationToken>())).ReturnsAsync(p1);

        // Conflict with another product
        var conflict = await handler.Handle(new ChangeProductSkuCommand(1, "SKU-002", "u2"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Conflict, conflict.Status);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

        // Same product keeping its own SKU -> allowed
        var same = await handler.Handle(new ChangeProductSkuCommand(1, "SKU-001", "u2"), CancellationToken.None);
        Assert.IsTrue(same.IsSuccess);

        // New unique SKU -> succeeds
        var ok = await handler.Handle(new ChangeProductSkuCommand(1, "SKU-999", "u2"), CancellationToken.None);
        Assert.IsTrue(ok.IsSuccess);
        Assert.AreEqual("SKU-999", p1.SKU);

        // Not found
        var notFound = await handler.Handle(new ChangeProductSkuCommand(999, "SKU-888", "u2"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, notFound.Status);
    }

    [TestMethod]
    public async Task ChangeProductBarcodeHandler_FoundAndNotFound_ShouldUpdateOrReturnNotFound()
    {
        var product = ProductTestData.CreateProduct();
        _productRepo.Setup(r => r.FindProductByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        var handler = new ChangeProductBarcodeHandler(_commitChanges.Object, _productRepo.Object);

        var ok = await handler.Handle(new ChangeProductBarcodeCommand(1, "9876543210", "u2"), CancellationToken.None);
        Assert.IsTrue(ok.IsSuccess);
        Assert.AreEqual("9876543210", product.Barcode);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        var missing = await handler.Handle(new ChangeProductBarcodeCommand(99, "9876543210", "u2"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missing.Status);
    }

    [TestMethod]
    public async Task ChangeProductBrandHandler_ValidNullAndNotFound_ShouldBehaveCorrectly()
    {
        var product = ProductTestData.CreateProduct();
        var brand = BrandTestData.CreateBrand();
        _productRepo.Setup(r => r.FindProductByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);

        var handler = new ChangeProductBrandHandler(_commitChanges.Object, _productRepo.Object, _brandRepo.Object);

        var ok = await handler.Handle(new ChangeProductBrandCommand(1, brand.Id, "u2"), CancellationToken.None);
        Assert.IsTrue(ok.IsSuccess);
        Assert.AreEqual(brand.Id, product.BrandId);

        // Clear brand to null
        var cleared = await handler.Handle(new ChangeProductBrandCommand(1, null, "u2"), CancellationToken.None);
        Assert.IsTrue(cleared.IsSuccess);
        Assert.IsNull(product.BrandId);

        // Brand not found
        var missingBrand = await handler.Handle(new ChangeProductBrandCommand(1, Guid.NewGuid(), "u2"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missingBrand.Status);

        // Product not found
        var missingProduct = await handler.Handle(new ChangeProductBrandCommand(99, brand.Id, "u2"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missingProduct.Status);
    }

    [TestMethod]
    public async Task ChangeProductCategoryHandler_ValidAndNotFound_ShouldBehaveCorrectly()
    {
        var product = ProductTestData.CreateProduct();
        var category = CategoryTestData.CreateCategory();
        _productRepo.Setup(r => r.FindProductByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _categoryRepo.Setup(r => r.FindCategoryById(5, It.IsAny<CancellationToken>())).ReturnsAsync(category);

        var handler = new ChangeProductCategoryHandler(_commitChanges.Object, _productRepo.Object, _categoryRepo.Object);

        var ok = await handler.Handle(new ChangeProductCategoryCommand(1, 5, "u2"), CancellationToken.None);
        Assert.IsTrue(ok.IsSuccess);
        Assert.AreEqual(5, product.CategoryId);

        var missingCat = await handler.Handle(new ChangeProductCategoryCommand(1, 99, "u2"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missingCat.Status);

        var missingProd = await handler.Handle(new ChangeProductCategoryCommand(99, 5, "u2"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missingProd.Status);
    }

    [TestMethod]
    public async Task ChangeProductUnitOfMeasurementHandler_ValidAndNotFound_ShouldBehaveCorrectly()
    {
        var product = ProductTestData.CreateProduct();
        var unit = UnitOfMeasurementTestData.CreateUnit();
        _productRepo.Setup(r => r.FindProductByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _unitRepo.Setup(r => r.FindByIdAsync(unit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(unit);

        var handler = new ChangeProductUnitOfMeasurementHandler(_commitChanges.Object, _productRepo.Object, _unitRepo.Object);

        var ok = await handler.Handle(new ChangeProductUnitOfMeasurementCommand(1, unit.Id, "u2"), CancellationToken.None);
        Assert.IsTrue(ok.IsSuccess);
        Assert.AreEqual(unit.Id, product.UnitOfMeasurementId);

        var missingUnit = await handler.Handle(new ChangeProductUnitOfMeasurementCommand(1, Guid.NewGuid(), "u2"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missingUnit.Status);

        var missingProd = await handler.Handle(new ChangeProductUnitOfMeasurementCommand(99, unit.Id, "u2"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missingProd.Status);
    }

    [TestMethod]
    public async Task ProductLifecycleHandlers_ActivateDeactivateArchiveRestoreRemove_ShouldEnforceStateMachine()
    {
        var product = ProductTestData.CreateProduct();
        _productRepo.Setup(r => r.FindProductByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var activate = new ActivateProductHandler(_commitChanges.Object, _productRepo.Object);
        var deactivate = new DeactivateProductHandler(_commitChanges.Object, _productRepo.Object);
        var archive = new ArchiveProductHandler(_commitChanges.Object, _productRepo.Object);
        var restore = new RestoreProductHandler(_commitChanges.Object, _productRepo.Object);
        var remove = new RemoveProductHandler(_productRepo.Object, _productCmdRepo.Object, _commitChanges.Object);

        // Draft -> Activate -> Active
        Assert.IsTrue((await activate.Handle(new ActivateProductCommand(1, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(ProductStatus.Active, product.Status);

        // Active -> Activate again (idempotent)
        Assert.IsTrue((await activate.Handle(new ActivateProductCommand(1, "u2"), CancellationToken.None)).IsSuccess);

        // Active -> Archive (Conflict)
        Assert.AreEqual(ResultStatus.Conflict, (await archive.Handle(new ArchiveProductCommand(1, "u2"), CancellationToken.None)).Status);

        // Active -> Remove (Conflict)
        Assert.AreEqual(ResultStatus.Conflict, (await remove.Handle(new RemoveProductCommand(1), CancellationToken.None)).Status);

        // Active -> Deactivate -> Inactive
        Assert.IsTrue((await deactivate.Handle(new DeactivateProductCommand(1, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(ProductStatus.Inactive, product.Status);

        // Inactive -> Deactivate again (idempotent)
        Assert.IsTrue((await deactivate.Handle(new DeactivateProductCommand(1, "u2"), CancellationToken.None)).IsSuccess);

        // Inactive -> Archive -> Archived
        Assert.IsTrue((await archive.Handle(new ArchiveProductCommand(1, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(ProductStatus.Archived, product.Status);

        // Archived -> Archive again (idempotent)
        Assert.IsTrue((await archive.Handle(new ArchiveProductCommand(1, "u2"), CancellationToken.None)).IsSuccess);

        // Archived -> Activate (Conflict)
        Assert.AreEqual(ResultStatus.Conflict, (await activate.Handle(new ActivateProductCommand(1, "u2"), CancellationToken.None)).Status);

        // Archived -> Restore -> Draft
        Assert.IsTrue((await restore.Handle(new RestoreProductCommand(1, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(ProductStatus.Draft, product.Status);

        // Draft -> Restore throws DomainException
        await Assert.ThrowsExactlyAsync<DomainException>(() => restore.Handle(new RestoreProductCommand(1, "u2"), CancellationToken.None).AsTask());

        // Draft -> Remove succeeds
        Assert.IsTrue((await remove.Handle(new RemoveProductCommand(1), CancellationToken.None)).IsSuccess);
        _productCmdRepo.Verify(r => r.Remove(product), Times.Once);

        // NotFound checks
        Assert.AreEqual(ResultStatus.NotFound, (await activate.Handle(new ActivateProductCommand(99, "u2"), CancellationToken.None)).Status);
        Assert.AreEqual(ResultStatus.NotFound, (await deactivate.Handle(new DeactivateProductCommand(99, "u2"), CancellationToken.None)).Status);
        Assert.AreEqual(ResultStatus.NotFound, (await archive.Handle(new ArchiveProductCommand(99, "u2"), CancellationToken.None)).Status);
        Assert.AreEqual(ResultStatus.NotFound, (await restore.Handle(new RestoreProductCommand(99, "u2"), CancellationToken.None)).Status);
        Assert.AreEqual(ResultStatus.NotFound, (await remove.Handle(new RemoveProductCommand(99), CancellationToken.None)).Status);
    }

    [TestMethod]
    public async Task ProductQueryHandlers_ShouldReturnExpectedResults()
    {
        var product = ProductTestData.CreateProduct(name: "Mouse", sku: "MSE-01");
        _productRepo.Setup(r => r.ProductsAsync(It.IsAny<CancellationToken>())).ReturnsAsync([product]);
        _productRepo.Setup(r => r.FindProductByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _productRepo.Setup(r => r.FindProductByNameAsync("Mouse", It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _productRepo.Setup(r => r.FindProductBySku("MSE-01", It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var all = await new GetAllProductsHandler(_productRepo.Object).Handle(new GetAllProductsQuery(), CancellationToken.None);
        Assert.IsTrue(all.IsSuccess);
        Assert.HasCount(1, all.Value);

        var byId = await new GetProductByIdHandler(_productRepo.Object).Handle(new GetProductByIdQuery(1), CancellationToken.None);
        Assert.IsTrue(byId.IsSuccess);
        Assert.AreEqual("Mouse", byId.Value.Name);
        Assert.AreEqual(ResultStatus.NotFound, (await new GetProductByIdHandler(_productRepo.Object).Handle(new GetProductByIdQuery(404), CancellationToken.None)).Status);

        var byName = await new GetProductByNameHandler(_productRepo.Object).Handle(new GetProductByNameQuery("Mouse"), CancellationToken.None);
        Assert.IsTrue(byName.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, (await new GetProductByNameHandler(_productRepo.Object).Handle(new GetProductByNameQuery("None"), CancellationToken.None)).Status);

        var bySku = await new GetProductBySkuHandler(_productRepo.Object).Handle(new GetProductBySkuQuery("MSE-01"), CancellationToken.None);
        Assert.IsTrue(bySku.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, (await new GetProductBySkuHandler(_productRepo.Object).Handle(new GetProductBySkuQuery("NONE"), CancellationToken.None)).Status);
    }
}
