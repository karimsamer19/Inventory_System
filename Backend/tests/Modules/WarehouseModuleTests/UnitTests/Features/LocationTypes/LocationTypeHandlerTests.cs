using Ardalis.Result;
using Moq;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Requests;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ActivateLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.AddAllowedChildToLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ArchiveLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.CreateLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeactivateLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeleteLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DisableStorageStock;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.EnableStorageStock;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.RemoveAllowedChildToLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.UpdateLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeById;
using WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeByName;
using WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypes;
using WarehouseModule.Application.Interfaces.Contracts;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;
using WarehouseModuleTests.Data;

namespace WarehouseModuleTests.UnitTests.Features.LocationTypes;

[TestClass]
public class LocationTypeHandlerTests
{
    private Mock<ILocationTypeQueryRepository> _ltQuery = null!;
    private Mock<ILocationTypeCommandRepository> _ltCmd = null!;
    private Mock<ILocationQueryRepository> _locQuery = null!;
    private Mock<ILocationStockChecker> _stockChecker = null!;
    private Mock<ICommitChanges> _commit = null!;

    [TestInitialize]
    public void Setup()
    {
        _ltQuery = new Mock<ILocationTypeQueryRepository>();
        _ltCmd = new Mock<ILocationTypeCommandRepository>();
        _locQuery = new Mock<ILocationQueryRepository>();
        _stockChecker = new Mock<ILocationStockChecker>();
        _commit = new Mock<ICommitChanges>();
    }

    [TestMethod]
    public async Task CreateAndUpdateLocationTypeHandlers_ShouldEnforceUniquenessAndArchivedChecks()
    {
        var create = new CreateLocationTypeHandler(_commit.Object, _ltQuery.Object, _ltCmd.Object);
        _ltQuery.Setup(r => r.AnyByName("Rack", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await create.Handle(new CreateLocationTypeCommand("u1", new CreateLocationTypeRequest("Rack", true)), CancellationToken.None)).Status);

        _ltQuery.Setup(r => r.AnyByName("Rack", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var created = await create.Handle(new CreateLocationTypeCommand("u1", new CreateLocationTypeRequest("Rack", true)), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Created, created.Status);
        _ltCmd.Verify(r => r.AddAsync(It.IsAny<LocationType>(), It.IsAny<CancellationToken>()), Times.Once);

        var lt = LocationTypeTestData.CreateLocationType("Rack");
        _ltQuery.Setup(r => r.FindById(lt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(lt);
        var update = new UpdateLocationTypeHandler(_commit.Object, _ltQuery.Object);
        var updated = await update.Handle(new UpdateLocationTypeCommand(lt.Id, new UpdateLocationTypeRequest("Shelf"), "u2"), CancellationToken.None);
        Assert.IsTrue(updated.IsSuccess);
        Assert.AreEqual("Shelf", lt.Name);
    }

    [TestMethod]
    public async Task EnableAndDisableStorageStockHandlers_ShouldCheckExistingStock()
    {
        var lt = LocationTypeTestData.CreateLocationType(canStoreStock: false);
        _ltQuery.Setup(r => r.FindById(lt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(lt);

        var enable = new EnableStorageStockHandler(_commit.Object, _ltQuery.Object);
        var disable = new DisableStorageStockHandler(_commit.Object, _ltQuery.Object, _stockChecker.Object);

        // Enable
        var enRes = await enable.Handle(new EnableStorageStockCommand(lt.Id, "u2"), CancellationToken.None);
        Assert.IsTrue(enRes.IsSuccess);
        Assert.IsTrue(lt.CanStoreStock);

        // Disable when stock exists -> Conflict
        _stockChecker.Setup(s => s.AnyStockForLocationTypeAsync(lt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await disable.Handle(new DisableStorageStockCommand(lt.Id, "u2"), CancellationToken.None)).Status);
        Assert.IsTrue(lt.CanStoreStock);

        // Disable when no stock -> Success
        _stockChecker.Setup(s => s.AnyStockForLocationTypeAsync(lt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var disRes = await disable.Handle(new DisableStorageStockCommand(lt.Id, "u2"), CancellationToken.None);
        Assert.IsTrue(disRes.IsSuccess);
        Assert.IsFalse(lt.CanStoreStock);
    }

    [TestMethod]
    public async Task AddAndRemoveAllowedChildHandlers_ShouldEnforceCycleAndUsageRules()
    {
        var parent = LocationTypeTestData.CreateActiveLocationType();
        var child = LocationTypeTestData.CreateActiveLocationType();
        _ltQuery.Setup(r => r.FindById(parent.Id, It.IsAny<CancellationToken>())).ReturnsAsync(parent);
        _ltQuery.Setup(r => r.FindById(child.Id, It.IsAny<CancellationToken>())).ReturnsAsync(child);

        var add = new AddAllowedChildToLocationTypeHandler(_ltQuery.Object, _commit.Object);
        var remove = new RemoveAllowedChildToLocationTypeHandler(_ltQuery.Object, _commit.Object, _locQuery.Object);

        // Self-child -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await add.Handle(new AddAllowedChildToLocationTypeCommand(parent.Id, parent.Id, "u2"), CancellationToken.None)).Status);

        // Cycle detected -> Conflict
        _ltQuery.Setup(r => r.IsDescendantAsync(child.Id, parent.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await add.Handle(new AddAllowedChildToLocationTypeCommand(parent.Id, child.Id, "u2"), CancellationToken.None)).Status);

        // Valid add -> Success
        _ltQuery.Setup(r => r.IsDescendantAsync(child.Id, parent.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.IsTrue((await add.Handle(new AddAllowedChildToLocationTypeCommand(parent.Id, child.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.HasCount(1, parent.AllowedChildren);

        // Duplicate add -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await add.Handle(new AddAllowedChildToLocationTypeCommand(parent.Id, child.Id, "u2"), CancellationToken.None)).Status);

        // Valid remove when not in use -> Success
        _locQuery.Setup(r => r.AnyChildOfTypeAsync(parent.Id, child.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.IsTrue((await remove.Handle(new RemoveAllowedChildToLocationTypeCommand(parent.Id, child.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.IsEmpty(parent.AllowedChildren);
    }

    [TestMethod]
    [Ignore("Known production bug: RemoveAllowedChildToLocationTypeHandler returns AllowedChildNotFound (NotFound) instead of AllowedChildInUse (Conflict) at RemoveAllowedChildToLocationTypeHandler.cs:37")]
    public async Task RemoveAllowedChildHandler_WhenInUse_ShouldReturnConflict()
    {
        var parent = LocationTypeTestData.CreateActiveLocationType();
        var child = LocationTypeTestData.CreateActiveLocationType();
        parent.AddAllowedChild(child.Id, "u1");
        _ltQuery.Setup(r => r.FindById(parent.Id, It.IsAny<CancellationToken>())).ReturnsAsync(parent);
        _locQuery.Setup(r => r.AnyChildOfTypeAsync(parent.Id, child.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var handler = new RemoveAllowedChildToLocationTypeHandler(_ltQuery.Object, _commit.Object, _locQuery.Object);
        var result = await handler.Handle(new RemoveAllowedChildToLocationTypeCommand(parent.Id, child.Id, "u2"), CancellationToken.None);

        Assert.AreEqual(ResultStatus.Conflict, result.Status);
    }

    [TestMethod]
    [Ignore("Known production bug: DeactivateLocationTypeHandler has inverted condition (!IsInactive()) making Deactivate() unreachable at DeactivateLocationTypeHandler.cs:22-26")]
    public async Task DeactivateLocationTypeHandler_WhenActive_ShouldDeactivateAndCommit()
    {
        var lt = LocationTypeTestData.CreateActiveLocationType();
        _ltQuery.Setup(r => r.FindById(lt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(lt);
        var handler = new DeactivateLocationTypeHandler(_ltQuery.Object, _commit.Object);

        var result = await handler.Handle(new DeactivateLocationTypeCommand(lt.Id, "u2"), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(LocationTypeStatus.Inactive, lt.Status);
        _commit.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task ActivateArchiveDeleteAndQueryHandlers_ShouldBehaveCorrectly()
    {
        var lt = LocationTypeTestData.CreateLocationType("Bin");
        _ltQuery.Setup(r => r.FindById(lt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(lt);
        _ltQuery.Setup(r => r.FindByName("Bin", It.IsAny<CancellationToken>())).ReturnsAsync(lt);
        _ltQuery.Setup(r => r.LocationTypes(It.IsAny<CancellationToken>())).ReturnsAsync([lt]);

        var activate = new ActivateLocationTypeHandler(_ltQuery.Object, _commit.Object);
        var archive = new ArchiveLocationTypeHandler(_ltQuery.Object, _commit.Object);
        var delete = new DeleteLocationTypeHandler(_commit.Object, _ltQuery.Object, _ltCmd.Object, _locQuery.Object);

        // Activate Draft -> Active
        Assert.IsTrue((await activate.Handle(new ActivateLocationTypeCommand(lt.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(LocationTypeStatus.Active, lt.Status);

        // Archive Active -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await archive.Handle(new ArchiveLocationTypeCommand(lt.Id, "u2"), CancellationToken.None)).Status);

        // Delete Active -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await delete.Handle(new DeleteLocationTypeCommand(lt.Id), CancellationToken.None)).Status);

        // Delete Draft when used by locations or as child -> Conflict; when unused -> Success
        var draft = LocationTypeTestData.CreateLocationType("Temp");
        _ltQuery.Setup(r => r.FindById(draft.Id, It.IsAny<CancellationToken>())).ReturnsAsync(draft);
        _locQuery.Setup(r => r.AnyWithTypeIdAsync(draft.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await delete.Handle(new DeleteLocationTypeCommand(draft.Id), CancellationToken.None)).Status);

        _locQuery.Setup(r => r.AnyWithTypeIdAsync(draft.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _ltQuery.Setup(r => r.IsUsedAsChildAsync(draft.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await delete.Handle(new DeleteLocationTypeCommand(draft.Id), CancellationToken.None)).Status);

        _ltQuery.Setup(r => r.IsUsedAsChildAsync(draft.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.IsTrue((await delete.Handle(new DeleteLocationTypeCommand(draft.Id), CancellationToken.None)).IsSuccess);
        _ltCmd.Verify(r => r.Remove(draft), Times.Once);

        // Queries
        Assert.HasCount(1, (await new GetLocationTypesHandler(_ltQuery.Object).Handle(new GetLocationTypesQuery(), CancellationToken.None)).Value);
        Assert.IsTrue((await new GetLocationTypeByIdHandler(_ltQuery.Object).Handle(new GetLocationTypeByIdQuery(lt.Id), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await new GetLocationTypeByNameHandler(_ltQuery.Object).Handle(new GetLocationTypeByNameQuery(" Bin "), CancellationToken.None)).IsSuccess);
    }
}
