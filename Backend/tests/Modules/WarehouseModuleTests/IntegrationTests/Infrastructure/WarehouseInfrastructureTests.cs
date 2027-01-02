using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WarehouseModule.Application.Interfaces.Contracts;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Infrastructure.Configuration;
using WarehouseModule.Infrastructure.Persistence;
using WarehouseModule.Infrastructure.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Infrastructure.Persistence.UnitOfWork;
using WarehouseModuleTests.Data;
using WarehouseModuleTests.IntegrationTests.Fixtures;

namespace WarehouseModuleTests.IntegrationTests.Infrastructure;

[TestClass]
public class WarehouseInfrastructureTests
{
    private static WarehouseDbContext NewContext() => new(WarehouseAssemblyFixture.Options);
    private static string Unique(string prefix) => $"{prefix}_{Guid.NewGuid():N}"[..Math.Min(prefix.Length + 9, 28)];

    [TestMethod]
    public void AddWarehouseInfrastructure_ShouldRegisterDbContextRepositoriesAndServices()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DB_HOST"] = "localhost",
                ["DB_PORT"] = "5433",
                ["DB_NAME"] = "TestWhDb",
                ["DB_USER"] = "test",
                ["DB_PASSWORD"] = "test"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddWarehouseInfrastructure(config);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<WarehouseDbContext>();
        Assert.AreEqual("Npgsql.EntityFrameworkCore.PostgreSQL", db.Database.ProviderName);
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IWarehouseCommandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IWarehouseQueryRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<ILocationCommandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<ILocationQueryRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<ILocationTypeCommandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<ILocationTypeQueryRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IPositionCommandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IPositionQueryRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IEmployeeCommandRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<IEmployeeQueryRepository>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<ICommitChanges>());
        Assert.IsNotNull(scope.ServiceProvider.GetRequiredService<ILocationStockChecker>());
    }

    [TestMethod]
    public async Task WarehouseRepositories_OwnedAddressCitextUniqueConstraintsAndCancellation_ShouldWorkInPostgres()
    {
        var name = Unique("Wh");
        var code = Unique("WC");
        var wh = WarehouseTestData.CreateWarehouse(name: name, code: code);

        await using (var ctx = NewContext())
        {
            await new WarehouseCommandRepository(ctx).AddAsync(wh, CancellationToken.None);
            await new CommitChanges(ctx).SaveChangesAsync(CancellationToken.None);
        }

        await using (var ctx = NewContext())
        {
            var repo = new WarehouseQueryRepository(ctx);
            Assert.IsTrue(await repo.ExistsWarehouseById(wh.Id, CancellationToken.None));
            Assert.IsTrue(await repo.ExistsWarehouseByName(name.ToLowerInvariant(), CancellationToken.None)); // citext case-insensitive!
            Assert.IsTrue(await repo.ExistsWarehouseByCode(wh.Code, CancellationToken.None));

            var loaded = await repo.FindWarehouseById(wh.Id, CancellationToken.None);
            Assert.IsNotNull(loaded);
            Assert.AreEqual(wh.Address.Street, loaded.Address.Street);
            Assert.AreEqual(wh.Address.PostalCode, loaded.Address.PostalCode);

            Assert.IsNotNull(await repo.FindWarehouseByName(name.ToUpperInvariant(), CancellationToken.None));
            Assert.IsNotNull(await repo.FindWarehouseByCode(wh.Code, CancellationToken.None));

            using var cts = new CancellationTokenSource();
            await cts.CancelAsync();
            await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => repo.Warehouses(cts.Token));
        }

        // Duplicate name (different case, citext) -> DbUpdateException
        await using (var dupCtx = NewContext())
        {
            dupCtx.Warehouses.Add(WarehouseTestData.CreateWarehouse(name: name.ToUpperInvariant(), code: Unique("WC2")));
            await Assert.ThrowsExactlyAsync<DbUpdateException>(() => dupCtx.SaveChangesAsync());
        }

        // Duplicate code -> DbUpdateException
        await using (var dupCodeCtx = NewContext())
        {
            dupCodeCtx.Warehouses.Add(WarehouseTestData.CreateWarehouse(name: Unique("Wh2"), code: code));
            await Assert.ThrowsExactlyAsync<DbUpdateException>(() => dupCodeCtx.SaveChangesAsync());
        }
    }

    [TestMethod]
    public async Task LocationTypeRepositories_RulesIsUsedAsChildAndBfsIsDescendant_ShouldWorkInPostgres()
    {
        var zone = LocationTypeTestData.CreateLocationType(name: Unique("Zone"));
        var aisle = LocationTypeTestData.CreateLocationType(name: Unique("Aisle"));
        var rack = LocationTypeTestData.CreateLocationType(name: Unique("Rack"));
        zone.AddAllowedChild(aisle.Id, "u1");
        aisle.AddAllowedChild(rack.Id, "u1");

        await using (var ctx = NewContext())
        {
            var cmd = new LocationTypeCommandRepository(ctx);
            await cmd.AddAsync(zone, CancellationToken.None);
            await cmd.AddAsync(aisle, CancellationToken.None);
            await cmd.AddAsync(rack, CancellationToken.None);
            await new CommitChanges(ctx).SaveChangesAsync(CancellationToken.None);
        }

        await using (var ctx = NewContext())
        {
            var repo = new LocationTypeQueryRepository(ctx);
            var loadedZone = await repo.FindById(zone.Id, CancellationToken.None);
            Assert.IsNotNull(loadedZone);
            Assert.HasCount(1, loadedZone.AllowedChildren);

            Assert.IsTrue(await repo.IsUsedAsChildAsync(aisle.Id, CancellationToken.None));
            Assert.IsTrue(await repo.IsUsedAsChildAsync(rack.Id, CancellationToken.None));
            Assert.IsFalse(await repo.IsUsedAsChildAsync(zone.Id, CancellationToken.None));

            // Multi-hop BFS: zone -> aisle -> rack
            Assert.IsTrue(await repo.IsDescendantAsync(zone.Id, rack.Id, CancellationToken.None));
            Assert.IsFalse(await repo.IsDescendantAsync(rack.Id, zone.Id, CancellationToken.None));
        }
    }

    [TestMethod]
    public async Task LocationRepositories_HierarchyBfsWarehouseChecksAndRestrictDelete_ShouldWorkInPostgres()
    {
        var wh = WarehouseTestData.CreateActiveWarehouse();
        wh = WarehouseTestData.CreateWarehouse(name: Unique("LocWh"), code: Unique("LWC"));
        wh.Activate("u1");
        var zoneType = LocationTypeTestData.CreateLocationType(name: Unique("ZType"));
        var rackType = LocationTypeTestData.CreateLocationType(name: Unique("RType"));
        var binType = LocationTypeTestData.CreateLocationType(name: Unique("BType"));

        var zoneLoc = WarehouseLocationTestData.CreateLocation(name: Unique("ZoneL"), code: Unique("ZL"), warehouseId: wh.Id, locationTypeId: zoneType.Id);
        zoneLoc.Activate("u1");
        var rackLoc = WarehouseLocationTestData.CreateLocation(name: Unique("RackL"), code: Unique("RL"), warehouseId: wh.Id, locationTypeId: rackType.Id, parentLocationId: zoneLoc.Id);
        var binLoc = WarehouseLocationTestData.CreateLocation(name: Unique("BinL"), code: Unique("BL"), warehouseId: wh.Id, locationTypeId: binType.Id, parentLocationId: rackLoc.Id);

        await using (var ctx = NewContext())
        {
            ctx.Warehouses.Add(wh);
            ctx.LocationTypes.AddRange(zoneType, rackType, binType);
            await ctx.SaveChangesAsync();

            var locCmd = new LocationCommandRepository(ctx);
            await locCmd.AddAsync(zoneLoc, CancellationToken.None);
            await locCmd.AddAsync(rackLoc, CancellationToken.None);
            await locCmd.AddAsync(binLoc, CancellationToken.None);
            await new CommitChanges(ctx).SaveChangesAsync(CancellationToken.None);
        }

        await using (var ctx = NewContext())
        {
            var repo = new LocationQueryRepository(ctx);
            var loadedZone = await repo.FindLocationById(zoneLoc.Id, CancellationToken.None);
            Assert.IsNotNull(loadedZone);
            Assert.IsNotNull(loadedZone.Warehouse);
            Assert.HasCount(1, loadedZone.Children);

            Assert.IsTrue(await repo.IsDescendantAsync(zoneLoc.Id, binLoc.Id, CancellationToken.None));
            Assert.IsFalse(await repo.IsDescendantAsync(binLoc.Id, zoneLoc.Id, CancellationToken.None));
            Assert.IsTrue(await repo.AnyChildOfTypeAsync(zoneType.Id, rackType.Id, CancellationToken.None));
            Assert.IsTrue(await repo.AnyWithTypeIdAsync(binType.Id, CancellationToken.None));
            Assert.IsTrue(await repo.AnyActiveLocationInWarehouseAsync(wh.Id, CancellationToken.None));
            Assert.IsTrue(await repo.AnyNonArchivedLocationInWarehouseAsync(wh.Id, CancellationToken.None));
            Assert.IsTrue(await repo.AnyLocationInWarehouseAsync(wh.Id, CancellationToken.None));

            var byWh = await repo.GetLocationsByWarehouseId(wh.Id, CancellationToken.None);
            Assert.HasCount(3, byWh);
            var children = await repo.GetChildrenByParentId(zoneLoc.Id, CancellationToken.None);
            Assert.HasCount(1, children);
        }

        // Delete parent location while child exists -> Restrict FK DbUpdateException
        await using (var delCtx = NewContext())
        {
            var p = await delCtx.Locations.FindAsync(zoneLoc.Id);
            delCtx.Locations.Remove(p!);
            await Assert.ThrowsExactlyAsync<DbUpdateException>(() => delCtx.SaveChangesAsync());
        }
    }

    [TestMethod]
    public async Task EmployeeAndPositionRepositories_FilteredUniqueIndexAndQueries_ShouldWorkInPostgres()
    {
        var wh = WarehouseTestData.CreateWarehouse(name: Unique("EmpWh"), code: Unique("EWC"));
        var pos = WarehousePositionTestData.CreatePosition(name: Unique("Pos"));
        var userId = Unique("usr");

        await using (var ctx = NewContext())
        {
            ctx.Warehouses.Add(wh);
            await new PositionCommandRepository(ctx).AddAsync(pos, CancellationToken.None);
            await new CommitChanges(ctx).SaveChangesAsync(CancellationToken.None);
        }

        var emp1 = WarehouseEmployeeTestData.CreateEmployee(userId: userId, warehouseId: wh.Id, positionId: pos.Id);
        await using (var ctx = NewContext())
        {
            await new EmployeeCommandRepository(ctx).AddAsync(emp1, CancellationToken.None);
            await new CommitChanges(ctx).SaveChangesAsync(CancellationToken.None);
        }

        // Duplicate active assignment for same (WarehouseId, UserId) -> filtered unique index DbUpdateException
        await using (var dupCtx = NewContext())
        {
            var dupEmp = WarehouseEmployeeTestData.CreateEmployee(userId: userId, warehouseId: wh.Id, positionId: pos.Id);
            dupCtx.Employees.Add(dupEmp);
            await Assert.ThrowsExactlyAsync<DbUpdateException>(() => dupCtx.SaveChangesAsync());
        }

        // Query checks
        await using (var ctx = NewContext())
        {
            var empRepo = new EmployeeQueryRepository(ctx);
            Assert.IsTrue(await empRepo.ExistsActiveAssignmentAsync(userId, wh.Id, CancellationToken.None));
            Assert.IsTrue(await empRepo.AnyActiveEmployeeInWarehouseAsync(wh.Id, CancellationToken.None));
            Assert.IsTrue(await empRepo.AnyEmployeeInWarehouseAsync(wh.Id, CancellationToken.None));

            var loaded = await empRepo.FindEmployeeById(emp1.Id, CancellationToken.None);
            Assert.IsNotNull(loaded);
            Assert.IsNotNull(loaded.Position);
            Assert.AreEqual(pos.Name, loaded.Position.Name);

            // End emp1 so filtered unique index allows re-assignment of same user to same warehouse!
            loaded.EndAssignment("admin");
            await new CommitChanges(ctx).SaveChangesAsync(CancellationToken.None);
        }

        // Re-assign same user to same warehouse -> succeeds because previous is Ended (Status == 2)
        await using (var ctx = NewContext())
        {
            var emp2 = WarehouseEmployeeTestData.CreateEmployee(userId: userId, warehouseId: wh.Id, positionId: pos.Id);
            await new EmployeeCommandRepository(ctx).AddAsync(emp2, CancellationToken.None);
            await new CommitChanges(ctx).SaveChangesAsync(CancellationToken.None);

            var byWh = await new EmployeeQueryRepository(ctx).GetEmployeesByWarehouseId(wh.Id, CancellationToken.None);
            Assert.HasCount(2, byWh);
        }
    }
}
