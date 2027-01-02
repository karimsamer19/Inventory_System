using System.Reflection;
using Ardalis.Result;
using Moq;
using ProductModule.Application.DTOs.BrandDTOs.Requests;
using ProductModule.Application.Features.BrandFeatures.Commands.ActivateBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.AddProductToBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.CreateBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.DeactivateBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.RemoveBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.RemoveProductToBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.UpdateBrandInfo;
using ProductModule.Application.Features.BrandFeatures.Queries.GetAllBrands;
using ProductModule.Application.Features.BrandFeatures.Queries.GetBrandById;
using ProductModule.Application.Features.BrandFeatures.Queries.GetBrandByName;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;
using ProductModuleTests.Data;

namespace ProductModuleTests.UnitTests.Features.Brands;

[TestClass]
public class BrandHandlerTests
{
    private Mock<IBrandRepository> _brandRepo = null!;
    private Mock<IBrandCommandRepository> _brandCmdRepo = null!;
    private Mock<IProductRepository> _productRepo = null!;
    private Mock<ICommitChanges> _commitChanges = null!;

    [TestInitialize]
    public void Setup()
    {
        _brandRepo = new Mock<IBrandRepository>();
        _brandCmdRepo = new Mock<IBrandCommandRepository>();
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
    public async Task CreateBrandHandler_ValidRequest_ShouldAddSaveAndReturnSuccess()
    {
        using var cts = new CancellationTokenSource();
        var handler = new CreateBrandHandler(_commitChanges.Object, _brandCmdRepo.Object);
        var command = new CreateBrandCommand(
            BrandTestData.ValidCreatorId,
            new CreateBrandRequest("Apple", "Tech company", "https://apple.com/logo.png"));

        var result = await handler.Handle(command, cts.Token);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual("Apple", result.Value.Name);
        Assert.AreEqual(BrandStatus.Inactive.ToString(), result.Value.Status);
        _brandCmdRepo.Verify(r => r.AddAsync(It.Is<Brand>(b => b.Name == "Apple"), cts.Token), Times.Once);
        _commitChanges.Verify(c => c.SaveChangesAsync(cts.Token), Times.Once);
    }

    [TestMethod]
    public async Task CreateBrandHandler_WhenCommitFails_ShouldPropagateException()
    {
        _commitChanges.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("DB failure"));
        var handler = new CreateBrandHandler(_commitChanges.Object, _brandCmdRepo.Object);
        var command = new CreateBrandCommand(
            BrandTestData.ValidCreatorId,
            new CreateBrandRequest("Apple", null, null));

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None).AsTask());
    }

    [TestMethod]
    public async Task UpdateBrandInfoHandler_WhenFound_ShouldUpdateAndCommit()
    {
        var brand = BrandTestData.CreateBrand();
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new UpdateBrandInfoHandler(_commitChanges.Object, _brandRepo.Object);

        var result = await handler.Handle(
            new UpdateBrandInfoCommand(BrandTestData.ValidUpdaterId, brand.Id, new UpdateBrandInfoRequest("HP", "Updated", null)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual("HP", result.Value.Name);
        Assert.AreEqual("HP", brand.Name);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task UpdateBrandInfoHandler_WhenNotFound_ShouldReturnNotFoundWithoutSaving()
    {
        _brandRepo.Setup(r => r.FindById(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Brand?)null);
        var handler = new UpdateBrandInfoHandler(_commitChanges.Object, _brandRepo.Object);

        var result = await handler.Handle(
            new UpdateBrandInfoCommand(BrandTestData.ValidUpdaterId, Guid.NewGuid(), new UpdateBrandInfoRequest("HP", null, null)),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task ActivateBrandHandler_WhenInactive_ShouldActivateAndCommit()
    {
        var brand = BrandTestData.CreateBrand();
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new ActivateBrandHandler(_commitChanges.Object, _brandRepo.Object);

        var result = await handler.Handle(new ActivateBrandCommand(brand.Id, BrandTestData.ValidUpdaterId), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(BrandStatus.Active, brand.Status);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task ActivateBrandHandler_WhenAlreadyActive_ShouldBeIdempotentWithoutSaving()
    {
        var brand = BrandTestData.CreateActiveBrand();
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new ActivateBrandHandler(_commitChanges.Object, _brandRepo.Object);

        var result = await handler.Handle(new ActivateBrandCommand(brand.Id, BrandTestData.ValidUpdaterId), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task ActivateBrandHandler_WhenNotFound_ShouldReturnNotFound()
    {
        _brandRepo.Setup(r => r.FindById(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Brand?)null);
        var handler = new ActivateBrandHandler(_commitChanges.Object, _brandRepo.Object);

        var result = await handler.Handle(new ActivateBrandCommand(Guid.NewGuid(), BrandTestData.ValidUpdaterId), CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }

    [TestMethod]
    public async Task DeactivateBrandHandler_WhenActive_ShouldDeactivateAndCommit()
    {
        var brand = BrandTestData.CreateActiveBrand();
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new DeactivateBrandHandler(_commitChanges.Object, _brandRepo.Object);

        var result = await handler.Handle(new DeactivateBrandCommand(brand.Id, BrandTestData.ValidUpdaterId), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(BrandStatus.Inactive, brand.Status);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task DeactivateBrandHandler_WhenAlreadyInactive_ShouldBeIdempotentWithoutSaving()
    {
        var brand = BrandTestData.CreateBrand();
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new DeactivateBrandHandler(_commitChanges.Object, _brandRepo.Object);

        var result = await handler.Handle(new DeactivateBrandCommand(brand.Id, BrandTestData.ValidUpdaterId), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task RemoveBrandHandler_WhenInactive_ShouldRemoveAndCommit()
    {
        var brand = BrandTestData.CreateBrand();
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new RemoveBrandHandler(_brandRepo.Object, _brandCmdRepo.Object, _commitChanges.Object);

        var result = await handler.Handle(new RemoveBrandCommand(brand.Id), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        _brandCmdRepo.Verify(r => r.Remove(brand), Times.Once);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task RemoveBrandHandler_WhenActive_ShouldReturnConflictWithoutRemoving()
    {
        var brand = BrandTestData.CreateActiveBrand();
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new RemoveBrandHandler(_brandRepo.Object, _brandCmdRepo.Object, _commitChanges.Object);

        var result = await handler.Handle(new RemoveBrandCommand(brand.Id), CancellationToken.None);

        Assert.AreEqual(ResultStatus.Conflict, result.Status);
        _brandCmdRepo.Verify(r => r.Remove(It.IsAny<Brand>()), Times.Never);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task RemoveBrandHandler_WhenNotFound_ShouldReturnNotFound()
    {
        _brandRepo.Setup(r => r.FindById(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Brand?)null);
        var handler = new RemoveBrandHandler(_brandRepo.Object, _brandCmdRepo.Object, _commitChanges.Object);

        var result = await handler.Handle(new RemoveBrandCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }

    [TestMethod]
    public async Task AddProductToBrandHandler_WhenBothExist_ShouldAddAndCommit()
    {
        var brand = BrandTestData.CreateBrand();
        var product = CreatePersistedProduct(10);
        _productRepo.Setup(r => r.FindProductByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new AddProductToBrandHandler(_brandRepo.Object, _productRepo.Object, _commitChanges.Object);

        var result = await handler.Handle(new AddProductToBrandCommand(10, brand.Id, BrandTestData.ValidUpdaterId), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.HasCount(1, brand.Products);
        _commitChanges.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task AddProductToBrandHandler_WhenProductOrBrandNotFound_ShouldReturnNotFound()
    {
        var handler = new AddProductToBrandHandler(_brandRepo.Object, _productRepo.Object, _commitChanges.Object);

        _productRepo.Setup(r => r.FindProductByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);
        var resProductMissing = await handler.Handle(new AddProductToBrandCommand(10, Guid.NewGuid(), BrandTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, resProductMissing.Status);

        _productRepo.Setup(r => r.FindProductByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(CreatePersistedProduct(10));
        _brandRepo.Setup(r => r.FindById(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Brand?)null);
        var resBrandMissing = await handler.Handle(new AddProductToBrandCommand(10, Guid.NewGuid(), BrandTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, resBrandMissing.Status);
    }

    [TestMethod]
    public async Task RemoveProductToBrandHandler_WhenProductOrBrandNotFound_ShouldReturnNotFound()
    {
        var handler = new RemoveProductToBrandHandlerr(_brandRepo.Object, _productRepo.Object, _commitChanges.Object);

        _productRepo.Setup(r => r.FindProductByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);
        var res1 = await handler.Handle(new RemoveProductToBrandCommand(10, Guid.NewGuid(), BrandTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, res1.Status);

        _productRepo.Setup(r => r.FindProductByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(CreatePersistedProduct(10));
        _brandRepo.Setup(r => r.FindById(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Brand?)null);
        var res2 = await handler.Handle(new RemoveProductToBrandCommand(10, Guid.NewGuid(), BrandTestData.ValidUpdaterId), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, res2.Status);
    }

    [TestMethod]
    public async Task GetAllBrandsHandler_ShouldReturnMappedBrands()
    {
        var brands = new List<Brand> { BrandTestData.CreateBrand("Dell"), BrandTestData.CreateBrand("HP") };
        _brandRepo.Setup(r => r.BrandsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(brands);
        var handler = new GetAllBrandsHandler(_brandRepo.Object);

        var result = await handler.Handle(new GetAllBrandsQuery(), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.HasCount(2, result.Value);
    }

    [TestMethod]
    public async Task GetBrandByIdHandler_FoundAndNotFound_ShouldReturnExpectedResults()
    {
        var brand = BrandTestData.CreateBrand("Dell");
        _brandRepo.Setup(r => r.FindById(brand.Id, It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new GetBrandByIdHandler(_brandRepo.Object);

        var found = await handler.Handle(new GetBrandByIdQuery(brand.Id), CancellationToken.None);
        Assert.IsTrue(found.IsSuccess);
        Assert.AreEqual(brand.Id, found.Value.Id);

        _brandRepo.Setup(r => r.FindById(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Brand?)null);
        var missing = await handler.Handle(new GetBrandByIdQuery(Guid.NewGuid()), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missing.Status);
    }

    [TestMethod]
    public async Task GetBrandByNameHandler_FoundAndNotFound_ShouldReturnExpectedResults()
    {
        var brand = BrandTestData.CreateBrand("Dell");
        _brandRepo.Setup(r => r.FindByName("Dell", It.IsAny<CancellationToken>())).ReturnsAsync(brand);
        var handler = new GetBrandByNameHandler(_brandRepo.Object);

        var found = await handler.Handle(new GetBrandByNameQuery("Dell"), CancellationToken.None);
        Assert.IsTrue(found.IsSuccess);
        Assert.AreEqual("Dell", found.Value.Name);

        var missing = await handler.Handle(new GetBrandByNameQuery("Unknown"), CancellationToken.None);
        Assert.AreEqual(ResultStatus.NotFound, missing.Status);
    }
}
