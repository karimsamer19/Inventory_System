using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Infrastructure.Configuration;
using ProductModule.Infrastructure.Persistence;
using ProductModule.Infrastructure.Persistence.Repositories.BrandRepository;
using ProductModule.Infrastructure.Persistence.Repositories.CategoryRepository;
using ProductModule.Infrastructure.Persistence.Repositories.ProductRepository;
using ProductModule.Infrastructure.Persistence.Repositories.UnitOfMeasurementRepository;
using ProductModule.Infrastructure.Persistence.UnitOfWork;
using ProductModule.Infrastructure.Repositories.Persistence.BrandRepository;
using ProductModuleTests.Data;
using ProductModuleTests.IntegrationTests.Fixtures;

namespace ProductModuleTests.IntegrationTests.Infrastructure;

[TestClass]
public class ProductInfrastructureTests
{
    private static ProductDbContext NewContext() => new(ProductAssemblyFixture.Options);
    private static string Unique(string prefix) => $"{prefix}_{Guid.NewGuid():N}"[..Math.Min(prefix.Length + 9, 40)];

    [TestMethod]
    public void AddProductInfrastructure_ShouldRegisterDbContextRepositoriesAndCommitChanges()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DB_HOST"] = "localhost",
                ["DB_PORT"] = "5433",
                ["DB_NAME"] = "TestProductDb",
                ["DB_USER"] = "test",
                ["DB_PASSWORD"] = "test"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddProductInfrastructure(config);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        Assert.AreEqual("Npgsql.EntityFrameworkCore.PostgreSQL", db.Database.ProviderName);
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IBrandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IBrandCommandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<ICategoryRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<ICategoryCommandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IProductRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IProductCommandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IUnitOfMeasurementRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IUnitOfMeasurementCommandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<ICommitChanges>());
    }

    [TestMethod]
    public async Task BrandRepositories_CrudQueriesExistenceAndCancellation_ShouldPersistToPostgres()
    {
        var brandName = Unique("Brand");
        var brand = BrandTestData.CreateBrand(name: brandName);

        await using (var writeCtx = NewContext())
        {
            var cmdRepo = new BrandCommandRepository(writeCtx);
            var uow = new CommitChanges(writeCtx);
            await cmdRepo.AddAsync(brand, CancellationToken.None);
            await uow.SaveChangesAsync(CancellationToken.None);
        }

        await using (var readCtx = NewContext())
        {
            var queryRepo = new BrandRepository(readCtx);
            Assert.IsTrue(await queryRepo.ExistsById(brand.Id, CancellationToken.None));
            Assert.IsTrue(await queryRepo.ExistsByName(brandName, CancellationToken.None));
            Assert.IsFalse(await queryRepo.ExistsByName(Unique("Missing"), CancellationToken.None));

            var byId = await queryRepo.FindById(brand.Id, CancellationToken.None);
            Assert.IsNotNull(byId);
            Assert.AreEqual(brandName, byId.Name);

            var byName = await queryRepo.FindByName(brandName, CancellationToken.None);
            Assert.IsNotNull(byName);
            Assert.AreEqual(brand.Id, byName.Id);

            var all = await queryRepo.BrandsAsync(CancellationToken.None);
            Assert.IsTrue(all.Any(b => b.Id == brand.Id));

            using var cts = new CancellationTokenSource();
            await cts.CancelAsync();
            await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => queryRepo.BrandsAsync(cts.Token));
        }

        // Remove
        await using (var delCtx = NewContext())
        {
            var queryRepo = new BrandRepository(delCtx);
            var cmdRepo = new BrandCommandRepository(delCtx);
            var entity = await queryRepo.FindById(brand.Id, CancellationToken.None);
            cmdRepo.Remove(entity!);
            await new CommitChanges(delCtx).SaveChangesAsync(CancellationToken.None);
        }

        await using (var verifyCtx = NewContext())
        {
            Assert.IsFalse(await new BrandRepository(verifyCtx).ExistsById(brand.Id, CancellationToken.None));
        }
    }

    [TestMethod]
    public async Task CategoryRepositories_CrudAndQueries_ShouldPersistToPostgres()
    {
        var title = Unique("Cat");
        var category = CategoryTestData.CreateCategory(title: title);

        await using (var writeCtx = NewContext())
        {
            await new CategoryCommandRepository(writeCtx).AddAsync(category, CancellationToken.None);
            await new CommitChanges(writeCtx).SaveChangesAsync(CancellationToken.None);
        }

        await using (var readCtx = NewContext())
        {
            var repo = new CategoryRepository(readCtx);
            var byId = await repo.FindCategoryById(category.Id, CancellationToken.None);
            Assert.IsNotNull(byId);
            Assert.AreEqual(title, byId.Title);

            var byTitle = await repo.FindCategoryByTitle(title, CancellationToken.None);
            Assert.IsNotNull(byTitle);
            Assert.AreEqual(category.Id, byTitle.Id);

            var all = await repo.CategoriesAsync(CancellationToken.None);
            Assert.IsTrue(all.Any(c => c.Id == category.Id));
        }
    }

    [TestMethod]
    public async Task UnitOfMeasurementRepositories_CrudAndExistenceChecks_ShouldPersistToPostgres()
    {
        var unitName = Unique("Unit");
        var symbol = $"s{Guid.NewGuid():N}"[..6];
        var unit = UnitOfMeasurementTestData.CreateUnit(name: unitName, symbol: symbol);

        await using (var writeCtx = NewContext())
        {
            await new UnitOfMeasurementCommandRepository(writeCtx).AddAsync(unit, CancellationToken.None);
            await new CommitChanges(writeCtx).SaveChangesAsync(CancellationToken.None);
        }

        await using (var readCtx = NewContext())
        {
            var repo = new UnitOfMeasurementRepository(readCtx);
            Assert.IsTrue(await repo.ExistsByIdAsync(unit.Id, CancellationToken.None));
            Assert.IsTrue(await repo.ExistsByNameAsync(unitName, CancellationToken.None));
            Assert.IsTrue(await repo.ExistsBySymbolAsync(symbol, CancellationToken.None));
            Assert.IsNotNull(await repo.FindByIdAsync(unit.Id, CancellationToken.None));
            Assert.IsNotNull(await repo.FindByNameAsync(unitName, CancellationToken.None));
            Assert.IsNotNull(await repo.FindBySymbolAsync(symbol, CancellationToken.None));
        }
    }

    [TestMethod]
    public async Task ProductRepositories_NavigationLoadingAndRestrictDeleteConstraints_ShouldBeEnforcedByPostgres()
    {
        var brand = BrandTestData.CreateBrand(name: Unique("PBrand"));
        var category = CategoryTestData.CreateCategory(title: Unique("PCat"));
        var unit = UnitOfMeasurementTestData.CreateUnit(name: Unique("PUnit"), symbol: $"u{Guid.NewGuid():N}"[..5]);
        var sku = Unique("SKU");
        var prodName = Unique("Prod");

        await using (var seedCtx = NewContext())
        {
            await seedCtx.Brands.AddAsync(brand);
            await seedCtx.Categories.AddAsync(category);
            await seedCtx.UnitsOfMeasurement.AddAsync(unit);
            await seedCtx.SaveChangesAsync();
        }

        var product = ProductTestData.CreateProduct(
            name: prodName,
            sku: sku,
            brandId: brand.Id,
            categoryId: category.Id,
            unitId: unit.Id);

        await using (var writeCtx = NewContext())
        {
            await new ProductCommandRepository(writeCtx).AddAsync(product, CancellationToken.None);
            await new CommitChanges(writeCtx).SaveChangesAsync(CancellationToken.None);
        }

        // Verify navigation property loading across fresh context
        await using (var readCtx = NewContext())
        {
            var repo = new ProductRepository(readCtx);
            var loaded = await repo.FindProductByIdAsync(product.Id, CancellationToken.None);
            Assert.IsNotNull(loaded);
            Assert.IsNotNull(loaded.Brand);
            Assert.IsNotNull(loaded.Category);
            Assert.IsNotNull(loaded.UnitOfMeasurement);
            Assert.AreEqual(brand.Id, loaded.Brand.Id);
            Assert.AreEqual(category.Id, loaded.Category.Id);
            Assert.AreEqual(unit.Id, loaded.UnitOfMeasurement.Id);

            Assert.IsNotNull(await repo.FindProductBySku(sku, CancellationToken.None));
            Assert.IsNotNull(await repo.FindProductByNameAsync(prodName, CancellationToken.None));
            Assert.IsTrue((await repo.ProductsAsync(CancellationToken.None)).Any(p => p.Id == product.Id));
        }

        // Verify Restrict delete behavior on Brand and Category (configured in ProductConfiguration)
        await using (var restrictCtx = NewContext())
        {
            var brandToDelete = await restrictCtx.Brands.FindAsync(brand.Id);
            restrictCtx.Brands.Remove(brandToDelete!);
            await Assert.ThrowsExactlyAsync<DbUpdateException>(() => restrictCtx.SaveChangesAsync());
        }

        await using (var restrictCatCtx = NewContext())
        {
            var catToDelete = await restrictCatCtx.Categories.FindAsync(category.Id);
            restrictCatCtx.Categories.Remove(catToDelete!);
            await Assert.ThrowsExactlyAsync<DbUpdateException>(() => restrictCatCtx.SaveChangesAsync());
        }

        // Verify FK constraint on nonexistent CategoryId
        await using (var fkCtx = NewContext())
        {
            var badProduct = ProductTestData.CreateProduct(
                name: Unique("Bad"),
                sku: Unique("BADSKU"),
                brandId: null,
                categoryId: 999999,
                unitId: unit.Id);
            await fkCtx.Products.AddAsync(badProduct);
            await Assert.ThrowsExactlyAsync<DbUpdateException>(() => fkCtx.SaveChangesAsync());
        }
    }
}
