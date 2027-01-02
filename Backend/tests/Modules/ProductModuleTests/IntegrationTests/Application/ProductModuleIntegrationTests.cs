using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductModule.Application.DTOs.BrandDTOs.Requests;
using ProductModule.Application.DTOs.CategoryDTOs.Requests;
using ProductModule.Application.DTOs.ProductDTOs.Requests;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;
using ProductModule.Application.Features.BrandFeatures.Commands.ActivateBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.CreateBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.DeactivateBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.RemoveBrand;
using ProductModule.Application.Features.CategoryFeatures.Commands.CreateCategory;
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
using ProductModule.Application.Features.ProductFeatures.Queries.GetProductById;
using ProductModule.Application.Features.ProductFeatures.Queries.GetProductBySku;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.CreateUnit;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Enums;
using ProductModule.Infrastructure.Persistence;
using ProductModule.Infrastructure.Persistence.Repositories.BrandRepository;
using ProductModule.Infrastructure.Persistence.Repositories.CategoryRepository;
using ProductModule.Infrastructure.Persistence.Repositories.ProductRepository;
using ProductModule.Infrastructure.Persistence.Repositories.UnitOfMeasurementRepository;
using ProductModule.Infrastructure.Persistence.UnitOfWork;
using ProductModule.Infrastructure.Repositories.Persistence.BrandRepository;
using ProductModuleTests.IntegrationTests.Fixtures;

namespace ProductModuleTests.IntegrationTests.Application;

[TestClass]
public class ProductModuleIntegrationTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddDbContext<ProductDbContext>(opt => opt.UseNpgsql(ProductAssemblyFixture.ConnectionString));
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<IBrandCommandRepository, BrandCommandRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryCommandRepository, CategoryCommandRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductCommandRepository, ProductCommandRepository>();
        services.AddScoped<IUnitOfMeasurementRepository, UnitOfMeasurementRepository>();
        services.AddScoped<IUnitOfMeasurementCommandRepository, UnitOfMeasurementCommandRepository>();
        services.AddScoped<ICommitChanges, CommitChanges>();
        return services.BuildServiceProvider();
    }

    private static string Unique(string prefix) => $"{prefix}_{Guid.NewGuid():N}"[..Math.Min(prefix.Length + 9, 40)];

    [TestMethod]
    public async Task ProductFullLifecycle_WithRealHandlersAndPostgres_ShouldPersistAllChanges()
    {
        await using var sp = BuildProvider();

        Guid brand1Id, brand2Id, unit1Id, unit2Id;
        int cat1Id, cat2Id, productId;
        var sku1 = Unique("SKU1");
        var sku2 = Unique("SKU2");

        // 1. Seed Brand, Category, Unit via real Create handlers
        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var createBrand = new CreateBrandHandler(s.GetRequiredService<ICommitChanges>(), s.GetRequiredService<IBrandCommandRepository>());
            var b1 = await createBrand.Handle(new CreateBrandCommand("u1", new CreateBrandRequest(Unique("Br1"), "Desc", null)), CancellationToken.None);
            var b2 = await createBrand.Handle(new CreateBrandCommand("u1", new CreateBrandRequest(Unique("Br2"), "Desc", null)), CancellationToken.None);
            brand1Id = b1.Value.Id;
            brand2Id = b2.Value.Id;

            var createCat = new CreateCategoryHandler(s.GetRequiredService<ICommitChanges>(), s.GetRequiredService<ICategoryCommandRepository>());
            var c1 = await createCat.Handle(new CreateCategoryCommand("u1", new CreateCategoryRequest(Unique("Cat1"), "Desc")), CancellationToken.None);
            var c2 = await createCat.Handle(new CreateCategoryCommand("u1", new CreateCategoryRequest(Unique("Cat2"), "Desc")), CancellationToken.None);
            cat1Id = c1.Value.Id;
            cat2Id = c2.Value.Id;

            var createUnit = new CreateUnitOfMeasurementHandler(
                s.GetRequiredService<IUnitOfMeasurementCommandRepository>(),
                s.GetRequiredService<IUnitOfMeasurementRepository>(),
                s.GetRequiredService<ICommitChanges>());
            var u1 = await createUnit.Handle(new CreateUnitOfMeasurementCommand("u1", new CreateUnitOfMeasurementRequest(Unique("Kg"), $"k{Guid.NewGuid():N}"[..5], null)), CancellationToken.None);
            var u2 = await createUnit.Handle(new CreateUnitOfMeasurementCommand("u1", new CreateUnitOfMeasurementRequest(Unique("Lb"), $"l{Guid.NewGuid():N}"[..5], null)), CancellationToken.None);
            unit1Id = u1.Value.Id;
            unit2Id = u2.Value.Id;
        }

        // 2. Create Product & test duplicate SKU conflict
        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var createProd = new CreateProductHandler(
                s.GetRequiredService<ICommitChanges>(),
                s.GetRequiredService<IProductCommandRepository>(),
                s.GetRequiredService<IProductRepository>(),
                s.GetRequiredService<ICategoryRepository>(),
                s.GetRequiredService<IBrandRepository>(),
                s.GetRequiredService<IUnitOfMeasurementRepository>());

            var created = await createProd.Handle(
                new CreateProductCommand("u1", new CreateProductRequest(Unique("Laptop"), "Pro", sku1, "111222333", brand1Id, cat1Id, unit1Id)),
                CancellationToken.None);
            Assert.IsTrue(created.IsSuccess);
            productId = created.Value.Id;

            var duplicate = await createProd.Handle(
                new CreateProductCommand("u1", new CreateProductRequest(Unique("Other"), "Pro", sku1, null, brand1Id, cat1Id, unit1Id)),
                CancellationToken.None);
            Assert.AreEqual(ResultStatus.Conflict, duplicate.Status);
        }

        // 3. Change SKU, Barcode, Brand, Category, Unit in fresh scope
        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var uow = s.GetRequiredService<ICommitChanges>();
            var prodRepo = s.GetRequiredService<IProductRepository>();

            Assert.IsTrue((await new ChangeProductSkuHandler(uow, prodRepo).Handle(new ChangeProductSkuCommand(productId, sku2, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new ChangeProductBarcodeHandler(uow, prodRepo).Handle(new ChangeProductBarcodeCommand(productId, "999888777", "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new ChangeProductBrandHandler(uow, prodRepo, s.GetRequiredService<IBrandRepository>()).Handle(new ChangeProductBrandCommand(productId, brand2Id, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new ChangeProductCategoryHandler(uow, prodRepo, s.GetRequiredService<ICategoryRepository>()).Handle(new ChangeProductCategoryCommand(productId, cat2Id, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new ChangeProductUnitOfMeasurementHandler(uow, prodRepo, s.GetRequiredService<IUnitOfMeasurementRepository>()).Handle(new ChangeProductUnitOfMeasurementCommand(productId, unit2Id, "u2"), CancellationToken.None)).IsSuccess);
        }

        // 4. Verify persisted changes via Query handlers in a fresh scope
        using (var scope = sp.CreateScope())
        {
            var prodRepo = scope.ServiceProvider.GetRequiredService<IProductRepository>();
            var bySku = await new GetProductBySkuHandler(prodRepo).Handle(new GetProductBySkuQuery(sku2), CancellationToken.None);
            Assert.IsTrue(bySku.IsSuccess);
            Assert.AreEqual(productId, bySku.Value.Id);
            Assert.AreEqual("999888777", bySku.Value.Barcode);
            Assert.AreEqual(brand2Id, bySku.Value.BrandId);
            Assert.AreEqual(cat2Id, bySku.Value.CategoryId);
            Assert.AreEqual(unit2Id, bySku.Value.UnitOfMeasurementId);
        }

        // 5. Lifecycle: Activate -> Deactivate -> Archive -> Restore -> Remove
        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var uow = s.GetRequiredService<ICommitChanges>();
            var prodRepo = s.GetRequiredService<IProductRepository>();

            Assert.IsTrue((await new ActivateProductHandler(uow, prodRepo).Handle(new ActivateProductCommand(productId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new DeactivateProductHandler(uow, prodRepo).Handle(new DeactivateProductCommand(productId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new ArchiveProductHandler(uow, prodRepo).Handle(new ArchiveProductCommand(productId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new RestoreProductHandler(uow, prodRepo).Handle(new RestoreProductCommand(productId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new RemoveProductHandler(prodRepo, s.GetRequiredService<IProductCommandRepository>(), uow).Handle(new RemoveProductCommand(productId), CancellationToken.None)).IsSuccess);
        }

        // 6. Verify deleted in fresh scope
        using (var scope = sp.CreateScope())
        {
            var prodRepo = scope.ServiceProvider.GetRequiredService<IProductRepository>();
            var afterDelete = await new GetProductByIdHandler(prodRepo).Handle(new GetProductByIdQuery(productId), CancellationToken.None);
            Assert.AreEqual(ResultStatus.NotFound, afterDelete.Status);
        }
    }

    [TestMethod]
    public async Task BrandActivateDeactivateRemove_WithRealPostgres_ShouldEnforceActiveRemovalRule()
    {
        await using var sp = BuildProvider();
        Guid brandId;

        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var created = await new CreateBrandHandler(s.GetRequiredService<ICommitChanges>(), s.GetRequiredService<IBrandCommandRepository>())
                .Handle(new CreateBrandCommand("u1", new CreateBrandRequest(Unique("DelBrand"), null, null)), CancellationToken.None);
            brandId = created.Value.Id;
        }

        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var uow = s.GetRequiredService<ICommitChanges>();
            var repo = s.GetRequiredService<IBrandRepository>();
            var cmdRepo = s.GetRequiredService<IBrandCommandRepository>();

            Assert.IsTrue((await new ActivateBrandHandler(uow, repo).Handle(new ActivateBrandCommand(brandId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.AreEqual(ResultStatus.Conflict, (await new RemoveBrandHandler(repo, cmdRepo, uow).Handle(new RemoveBrandCommand(brandId), CancellationToken.None)).Status);
            Assert.IsTrue((await new DeactivateBrandHandler(uow, repo).Handle(new DeactivateBrandCommand(brandId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new RemoveBrandHandler(repo, cmdRepo, uow).Handle(new RemoveBrandCommand(brandId), CancellationToken.None)).IsSuccess);
        }

        using (var scope = sp.CreateScope())
        {
            Assert.IsFalse(await scope.ServiceProvider.GetRequiredService<IBrandRepository>().ExistsById(brandId, CancellationToken.None));
        }
    }
}
