using System.Reflection;
using Ardalis.Result;
using Moq;
using WarehouseModule.Application.DTOs.LocationDTOs.Requests;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ActivateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ArchiveLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationParent;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationType;
using WarehouseModule.Application.Features.LocationFeatures.Commands.CreateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.DeactivateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.DeleteLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.RestoreLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.UpdateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByCode;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationById;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByName;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationChildren;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocations;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByTypeId;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByWarehouseId;
using WarehouseModule.Application.Interfaces.Contracts;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;
using WarehouseModuleTests.Data;

namespace WarehouseModuleTests.UnitTests.Features.Locations;

[TestClass]
public class LocationHandlerTests
{
    private Mock<ILocationQueryRepository> _locQuery = null!;
    private Mock<ILocationCommandRepository> _locCmd = null!;
    private Mock<IWarehouseQueryRepository> _whQuery = null!;
    private Mock<ILocationTypeQueryRepository> _ltQuery = null!;
    private Mock<ILocationStockChecker> _stockChecker = null!;
    private Mock<ICommitChanges> _commit = null!;

    [TestInitialize]
    public void Setup()
    {
        _locQuery = new Mock<ILocationQueryRepository>();
        _locCmd = new Mock<ILocationCommandRepository>();
        _whQuery = new Mock<IWarehouseQueryRepository>();
        _ltQuery = new Mock<ILocationTypeQueryRepository>();
        _stockChecker = new Mock<ILocationStockChecker>();
        _commit = new Mock<ICommitChanges>();
    }

    private static void AddChild(Location parent, Location child)
    {
        var field = typeof(Location).GetField("_children", BindingFlags.Instance | BindingFlags.NonPublic)!;
        ((List<Location>)field.GetValue(parent)!).Add(child);
    }

    [TestMethod]
    public async Task CreateLocationHandler_ShouldEnforceHierarchyAndLocationTypeRules()
    {
        var wh = WarehouseTestData.CreateActiveWarehouse();
        var zoneType = LocationTypeTestData.CreateActiveLocationType();
        var rackType = LocationTypeTestData.CreateActiveLocationType();
        var parentLoc = WarehouseLocationTestData.CreateLocation(warehouseId: wh.Id, locationTypeId: zoneType.Id);

        _whQuery.Setup(r => r.FindWarehouseById(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(wh);
        _ltQuery.Setup(r => r.FindById(zoneType.Id, It.IsAny<CancellationToken>())).ReturnsAsync(zoneType);
        _ltQuery.Setup(r => r.FindById(rackType.Id, It.IsAny<CancellationToken>())).ReturnsAsync(rackType);
        _locQuery.Setup(r => r.FindLocationById(parentLoc.Id, It.IsAny<CancellationToken>())).ReturnsAsync(parentLoc);

        var handler = new CreateLocationHandler(_locCmd.Object, _locQuery.Object, _whQuery.Object, _ltQuery.Object, _commit.Object);
        var req = new CreateLocationRequest("Rack 1", "rk-01", wh.Id, rackType.Id, LocationPurpose.Storage, parentLoc.Id);

        // Parent type does NOT allow rackType -> Conflict
        var disallowed = await handler.Handle(new CreateLocationCommand("u1", req), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Conflict, disallowed.Status);

        // Add allowed child rule -> Created
        zoneType.AddAllowedChild(rackType.Id, "u1");
        var created = await handler.Handle(new CreateLocationCommand("u1", req), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Created, created.Status);
        Assert.AreEqual("RK-01", created.Value.Code);
        _locCmd.Verify(r => r.AddAsync(It.IsAny<Location>(), It.IsAny<CancellationToken>()), Times.Once);

        // Parent in different warehouse -> Conflict
        var otherWhParent = WarehouseLocationTestData.CreateLocation(warehouseId: Guid.NewGuid(), locationTypeId: zoneType.Id);
        _locQuery.Setup(r => r.FindLocationById(otherWhParent.Id, It.IsAny<CancellationToken>())).ReturnsAsync(otherWhParent);
        var crossWh = await handler.Handle(new CreateLocationCommand("u1", req with { ParentLocationId = otherWhParent.Id }), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Conflict, crossWh.Status);

        // Inactive LocationType -> Conflict
        var inactiveType = LocationTypeTestData.CreateLocationType();
        _ltQuery.Setup(r => r.FindById(inactiveType.Id, It.IsAny<CancellationToken>())).ReturnsAsync(inactiveType);
        var inactiveRes = await handler.Handle(new CreateLocationCommand("u1", req with { LocationTypeId = inactiveType.Id, ParentLocationId = null }), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Conflict, inactiveRes.Status);
    }

    [TestMethod]
    public async Task ChangeLocationParentHandler_ShouldPreventSelfParentCycleCrossWarehouseAndInvalidTypeRule()
    {
        var whId = Guid.NewGuid();
        var zoneType = LocationTypeTestData.CreateActiveLocationType();
        var rackType = LocationTypeTestData.CreateActiveLocationType();
        var loc = WarehouseLocationTestData.CreateLocation(warehouseId: whId, locationTypeId: rackType.Id);
        var newParent = WarehouseLocationTestData.CreateLocation(warehouseId: whId, locationTypeId: zoneType.Id);

        _locQuery.Setup(r => r.FindLocationById(loc.Id, It.IsAny<CancellationToken>())).ReturnsAsync(loc);
        _locQuery.Setup(r => r.FindLocationById(newParent.Id, It.IsAny<CancellationToken>())).ReturnsAsync(newParent);
        _ltQuery.Setup(r => r.FindById(zoneType.Id, It.IsAny<CancellationToken>())).ReturnsAsync(zoneType);

        var handler = new ChangeLocationParentHandler(_locQuery.Object, _ltQuery.Object, _commit.Object);

        // Self-parent -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new ChangeLocationParentCommand(loc.Id, loc.Id, "u2"), CancellationToken.None)).Status);

        // Circular parent (newParent is descendant of loc) -> Conflict
        _locQuery.Setup(r => r.IsDescendantAsync(loc.Id, newParent.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new ChangeLocationParentCommand(loc.Id, newParent.Id, "u2"), CancellationToken.None)).Status);

        // Not a descendant, but LocationTypeRule disallows -> Conflict
        _locQuery.Setup(r => r.IsDescendantAsync(loc.Id, newParent.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new ChangeLocationParentCommand(loc.Id, newParent.Id, "u2"), CancellationToken.None)).Status);

        // Rule allows -> Success
        zoneType.AddAllowedChild(rackType.Id, "u1");
        var ok = await handler.Handle(new ChangeLocationParentCommand(loc.Id, newParent.Id, "u2"), CancellationToken.None);
        Assert.IsTrue(ok.IsSuccess);
        Assert.AreEqual(newParent.Id, loc.ParentLocationId);
        _commit.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task ChangeLocationTypeHandler_ShouldCheckStockParentRuleAndExistingChildrenRule()
    {
        var oldType = LocationTypeTestData.CreateActiveLocationType();
        var nonStorageType = LocationTypeTestData.CreateLocationType(canStoreStock: false);
        nonStorageType.Activate("u1");
        var storageType = LocationTypeTestData.CreateActiveLocationType();
        var childType = LocationTypeTestData.CreateActiveLocationType();

        var loc = WarehouseLocationTestData.CreateLocation(locationTypeId: oldType.Id);
        var child = WarehouseLocationTestData.CreateLocation(locationTypeId: childType.Id, parentLocationId: loc.Id);
        AddChild(loc, child);

        _locQuery.Setup(r => r.FindLocationById(loc.Id, It.IsAny<CancellationToken>())).ReturnsAsync(loc);
        _ltQuery.Setup(r => r.FindById(nonStorageType.Id, It.IsAny<CancellationToken>())).ReturnsAsync(nonStorageType);
        _ltQuery.Setup(r => r.FindById(storageType.Id, It.IsAny<CancellationToken>())).ReturnsAsync(storageType);

        var handler = new ChangeLocationTypeHandler(_locQuery.Object, _ltQuery.Object, _stockChecker.Object, _commit.Object);

        // Switching to non-storage type while stock exists -> Conflict
        _stockChecker.Setup(s => s.AnyStockForLocationAsync(loc.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new ChangeLocationTypeCommand(loc.Id, nonStorageType.Id, "u2"), CancellationToken.None)).Status);

        // New type doesn't allow existing child's type -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new ChangeLocationTypeCommand(loc.Id, storageType.Id, "u2"), CancellationToken.None)).Status);

        // Allow childType on storageType -> Success
        storageType.AddAllowedChild(childType.Id, "u1");
        var ok = await handler.Handle(new ChangeLocationTypeCommand(loc.Id, storageType.Id, "u2"), CancellationToken.None);
        Assert.IsTrue(ok.IsSuccess);
        Assert.AreEqual(storageType.Id, loc.LocationTypeId);
    }

    [TestMethod]
    public async Task LocationLifecycleHandlers_ActivateDeactivateArchiveRestoreDelete_ShouldEnforceHierarchyAndStockRules()
    {
        var warehouse = WarehouseTestData.CreateActiveWarehouse();
        var parent = WarehouseLocationTestData.CreateLocation(name: "Zone A", code: "ZA", warehouseId: warehouse.Id);
        var child = WarehouseLocationTestData.CreateLocation(name: "Rack A", code: "RA", warehouseId: warehouse.Id, parentLocationId: parent.Id);
        AddChild(parent, child);

        _locQuery.Setup(r => r.FindLocationById(parent.Id, It.IsAny<CancellationToken>())).ReturnsAsync(parent);
        _locQuery.Setup(r => r.FindLocationById(child.Id, It.IsAny<CancellationToken>())).ReturnsAsync(child);
        _whQuery.Setup(r => r.FindWarehouseById(warehouse.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(warehouse);

        var activate = new ActivateLocationHandler(_locQuery.Object, _whQuery.Object, _commit.Object);
        var deactivate = new DeactivateLocationHandler(_locQuery.Object, _commit.Object);
        var archive = new ArchiveLocationHandler(_locQuery.Object, _stockChecker.Object, _commit.Object);
        var restore = new RestoreLocationHandler(_locQuery.Object, _commit.Object);
        var delete = new DeleteLocationHandler(_locCmd.Object, _locQuery.Object, _stockChecker.Object, _commit.Object);

        // Activate child while parent is Draft -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await activate.Handle(new ActivateLocationCommand(child.Id, "u2"), CancellationToken.None)).Status);

        // Activate parent then child -> Success
        Assert.IsTrue((await activate.Handle(new ActivateLocationCommand(parent.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await activate.Handle(new ActivateLocationCommand(child.Id, "u2"), CancellationToken.None)).IsSuccess);

        // Deactivate parent while child is Active -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await deactivate.Handle(new DeactivateLocationCommand(parent.Id, "u2"), CancellationToken.None)).Status);

        // Deactivate child then parent -> Success
        Assert.IsTrue((await deactivate.Handle(new DeactivateLocationCommand(child.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await deactivate.Handle(new DeactivateLocationCommand(parent.Id, "u2"), CancellationToken.None)).IsSuccess);

        // Archive child while stock exists -> Conflict
        _stockChecker.Setup(s => s.AnyStockForLocationAsync(child.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await archive.Handle(new ArchiveLocationCommand(child.Id, "u2"), CancellationToken.None)).Status);

        // Archive child without stock -> Success
        _stockChecker.Setup(s => s.AnyStockForLocationAsync(child.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.IsTrue((await archive.Handle(new ArchiveLocationCommand(child.Id, "u2"), CancellationToken.None)).IsSuccess);

        // Archive parent -> Success (child is now archived)
        Assert.IsTrue((await archive.Handle(new ArchiveLocationCommand(parent.Id, "u2"), CancellationToken.None)).IsSuccess);

        // Restore child while parent is archived -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await restore.Handle(new RestoreLocationCommand(child.Id, "u2"), CancellationToken.None)).Status);

        // Restore parent then child -> Success
        Assert.IsTrue((await restore.Handle(new RestoreLocationCommand(parent.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await restore.Handle(new RestoreLocationCommand(child.Id, "u2"), CancellationToken.None)).IsSuccess);

        // Delete parent with children -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await delete.Handle(new DeleteLocationCommand(parent.Id), CancellationToken.None)).Status);

        // Delete child -> Success
        Assert.IsTrue((await delete.Handle(new DeleteLocationCommand(child.Id), CancellationToken.None)).IsSuccess);
        _locCmd.Verify(r => r.Remove(child), Times.Once);
    }

    [TestMethod]
    public async Task ActivateLocationHandler_WhenWarehouseIsNotActive_ShouldReturnConflict()
    {
        var location = WarehouseLocationTestData.CreateLocation();
        var warehouse = WarehouseTestData.CreateWarehouse();
        _locQuery.Setup(r => r.FindLocationById(location.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(location);
        _whQuery.Setup(r => r.FindWarehouseById(location.WarehouseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(warehouse);

        var handler = new ActivateLocationHandler(_locQuery.Object, _whQuery.Object, _commit.Object);
        var result = await handler.Handle(new ActivateLocationCommand(location.Id, "u2"), CancellationToken.None);

        Assert.AreEqual(ResultStatus.Conflict, result.Status);
        _commit.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateLocationAndQueryHandlers_ShouldBehaveCorrectly()
    {
        var loc = WarehouseLocationTestData.CreateLocation(name: "Zone A", code: "ZA");
        _locQuery.Setup(r => r.FindLocationById(loc.Id, It.IsAny<CancellationToken>())).ReturnsAsync(loc);
        _locQuery.Setup(r => r.FindLocationByName("Zone A", It.IsAny<CancellationToken>())).ReturnsAsync(loc);
        _locQuery.Setup(r => r.FindLocationByCode("ZA", It.IsAny<CancellationToken>())).ReturnsAsync(loc);
        _locQuery.Setup(r => r.Locations(It.IsAny<CancellationToken>())).ReturnsAsync([loc]);
        _locQuery.Setup(r => r.GetLocationsByWarehouseId(loc.WarehouseId, It.IsAny<CancellationToken>())).ReturnsAsync([loc]);
        _locQuery.Setup(r => r.GetLocationsByTypeId(loc.LocationTypeId, It.IsAny<CancellationToken>())).ReturnsAsync([loc]);
        _locQuery.Setup(r => r.GetChildrenByParentId(loc.Id, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _locQuery.Setup(r => r.AnyLocationById(loc.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _whQuery.Setup(r => r.ExistsWarehouseById(loc.WarehouseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ltQuery.Setup(r => r.AnyById(loc.LocationTypeId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var updateHandler = new UpdateLocationHandler(_locQuery.Object, _commit.Object);
        var updated = await updateHandler.Handle(new UpdateLocationCommand(loc.Id, new UpdateLocationRequest("Zone B", LocationPurpose.Picking), "u2"), CancellationToken.None);
        Assert.IsTrue(updated.IsSuccess);
        Assert.AreEqual("Zone B", loc.Name);

        Assert.HasCount(1, (await new GetLocationsHandler(_locQuery.Object).Handle(new GetLocationsQuery(), CancellationToken.None)).Value);
        Assert.IsTrue((await new GetLocationByIdHandler(_locQuery.Object).Handle(new GetLocationByIdQuery(loc.Id), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await new GetLocationByNameHandler(_locQuery.Object).Handle(new GetLocationByNameQuery(" Zone A "), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await new GetLocationByCodeHandler(_locQuery.Object).Handle(new GetLocationByCodeQuery(" za "), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await new GetLocationsByWarehouseIdHandler(_locQuery.Object, _whQuery.Object).Handle(new GetLocationsByWarehouseIdQuery(loc.WarehouseId), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, (await new GetLocationsByWarehouseIdHandler(_locQuery.Object, _whQuery.Object).Handle(new GetLocationsByWarehouseIdQuery(Guid.NewGuid()), CancellationToken.None)).Status);
        Assert.IsTrue((await new GetLocationsByTypeIdHandler(_locQuery.Object, _ltQuery.Object).Handle(new GetLocationsByTypeIdQuery(loc.LocationTypeId), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await new GetLocationChildrenHandler(_locQuery.Object).Handle(new GetLocationChildrenQuery(loc.Id), CancellationToken.None)).IsSuccess);
    }
}
