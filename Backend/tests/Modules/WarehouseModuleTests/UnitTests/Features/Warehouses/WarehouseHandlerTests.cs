using Ardalis.Result;
using Moq;
using WarehouseModule.Application.DTOs.WarehouseDTOs;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Requests;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.ActivateWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.ArchiveWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.ChangeWarehouseAddress;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.CreateWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeactivateWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeleteWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.RestoreWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.UpdateWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByCode;
using WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseById;
using WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByName;
using WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;
using WarehouseModuleTests.Data;

namespace WarehouseModuleTests.UnitTests.Features.Warehouses;

[TestClass]
public class WarehouseHandlerTests
{
    private Mock<IWarehouseQueryRepository> _whQuery = null!;
    private Mock<IWarehouseCommandRepository> _whCmd = null!;
    private Mock<ILocationQueryRepository> _locQuery = null!;
    private Mock<IEmployeeQueryRepository> _empQuery = null!;
    private Mock<ICommitChanges> _commit = null!;

    [TestInitialize]
    public void Setup()
    {
        _whQuery = new Mock<IWarehouseQueryRepository>();
        _whCmd = new Mock<IWarehouseCommandRepository>();
        _locQuery = new Mock<ILocationQueryRepository>();
        _empQuery = new Mock<IEmployeeQueryRepository>();
        _commit = new Mock<ICommitChanges>();
    }

    private static AddressDto ValidAddress() => new("123 Main St", "Cairo", "Cairo", "Egypt", "11511");

    [TestMethod]
    public async Task CreateWarehouseHandler_ValidAndDuplicateNameOrCode_ShouldBehaveCorrectly()
    {
        var handler = new CreateWarehouseHandler(_whCmd.Object, _whQuery.Object, _commit.Object);
        var req = new CreateWarehouseRequest("  Main WH  ", " wh-01 ", ValidAddress());

        _whQuery.Setup(r => r.ExistsWarehouseByName("Main WH", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new CreateWarehouseCommand("u1", req), CancellationToken.None)).Status);

        _whQuery.Setup(r => r.ExistsWarehouseByName("Main WH", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _whQuery.Setup(r => r.ExistsWarehouseByCode("WH-01", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new CreateWarehouseCommand("u1", req), CancellationToken.None)).Status);

        _whQuery.Setup(r => r.ExistsWarehouseByCode("WH-01", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var created = await handler.Handle(new CreateWarehouseCommand("u1", req), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Created, created.Status);
        Assert.AreEqual("WH-01", created.Value.Code);
        _whCmd.Verify(r => r.AddAsync(It.IsAny<Warehouse>(), It.IsAny<CancellationToken>()), Times.Once);
        _commit.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task UpdateWarehouseHandler_NoOpCaseOnlyDuplicateArchivedAndSuccess_ShouldBehaveCorrectly()
    {
        var handler = new UpdateWarehouseHandler(_whQuery.Object, _commit.Object);
        var wh = WarehouseTestData.CreateWarehouse(name: "Main Warehouse");
        _whQuery.Setup(r => r.FindWarehouseById(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(wh);

        // Exact same name -> no-op without saving
        var noOp = await handler.Handle(new UpdateWarehouseCommand(wh.Id, new UpdateWarehouseRequest("Main Warehouse"), "u2"), CancellationToken.None);
        Assert.IsTrue(noOp.IsSuccess);
        _commit.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

        // Case-only change -> succeeds without duplicate check
        var caseOnly = await handler.Handle(new UpdateWarehouseCommand(wh.Id, new UpdateWarehouseRequest("main warehouse"), "u2"), CancellationToken.None);
        Assert.IsTrue(caseOnly.IsSuccess);
        Assert.AreEqual("main warehouse", wh.Name);
        _commit.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        // Duplicate name -> conflict
        _whQuery.Setup(r => r.ExistsWarehouseByName("Other WH", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new UpdateWarehouseCommand(wh.Id, new UpdateWarehouseRequest("Other WH"), "u2"), CancellationToken.None)).Status);

        // Archived -> conflict
        var archived = WarehouseTestData.CreateArchivedWarehouse();
        _whQuery.Setup(r => r.FindWarehouseById(archived.Id, It.IsAny<CancellationToken>())).ReturnsAsync(archived);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new UpdateWarehouseCommand(archived.Id, new UpdateWarehouseRequest("Any"), "u2"), CancellationToken.None)).Status);

        // NotFound
        Assert.AreEqual(ResultStatus.NotFound, (await handler.Handle(new UpdateWarehouseCommand(Guid.NewGuid(), new UpdateWarehouseRequest("Any"), "u2"), CancellationToken.None)).Status);
    }

    [TestMethod]
    public async Task ChangeWarehouseAddressHandler_SameAddressChangedArchivedAndNotFound_ShouldBehaveCorrectly()
    {
        var handler = new ChangeWarehouseAddressHandler(_whQuery.Object, _commit.Object);
        var wh = WarehouseTestData.CreateWarehouse();
        _whQuery.Setup(r => r.FindWarehouseById(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(wh);

        // Identical address -> no-op
        var sameDto = new AddressDto(wh.Address.Street, wh.Address.City, wh.Address.State, wh.Address.Country, wh.Address.PostalCode);
        var noOp = await handler.Handle(new ChangeWarehouseAddressCommand(wh.Id, sameDto, "u2"), CancellationToken.None);
        Assert.IsTrue(noOp.IsSuccess);
        _commit.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

        // New address -> updates and saves
        var changed = await handler.Handle(new ChangeWarehouseAddressCommand(wh.Id, new AddressDto("99 New Rd", "Alex", "Alex", "Egypt", "21500"), "u2"), CancellationToken.None);
        Assert.IsTrue(changed.IsSuccess);
        Assert.AreEqual("Alex", wh.Address.City);
        _commit.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        // Archived -> conflict
        var archived = WarehouseTestData.CreateArchivedWarehouse();
        _whQuery.Setup(r => r.FindWarehouseById(archived.Id, It.IsAny<CancellationToken>())).ReturnsAsync(archived);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new ChangeWarehouseAddressCommand(archived.Id, ValidAddress(), "u2"), CancellationToken.None)).Status);

        // NotFound
        Assert.AreEqual(ResultStatus.NotFound, (await handler.Handle(new ChangeWarehouseAddressCommand(Guid.NewGuid(), ValidAddress(), "u2"), CancellationToken.None)).Status);
    }

    [TestMethod]
    public async Task ActivateDeactivateArchiveRestoreDeleteHandlers_ShouldEnforceBusinessRules()
    {
        var wh = WarehouseTestData.CreateWarehouse();
        _whQuery.Setup(r => r.FindWarehouseById(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(wh);

        var activate = new ActivateWarehouseHandler(_whQuery.Object, _commit.Object);
        var deactivate = new DeactivateWarehouseHandler(_whQuery.Object, _locQuery.Object, _commit.Object);
        var archive = new ArchiveWarehouseHandler(_whQuery.Object, _locQuery.Object, _empQuery.Object, _commit.Object);
        var restore = new RestoreWarehouseHandler(_whQuery.Object, _commit.Object);
        var delete = new DeleteWarehouseHandler(_whCmd.Object, _whQuery.Object, _locQuery.Object, _empQuery.Object, _commit.Object);

        // Activate Draft -> Active
        Assert.IsTrue((await activate.Handle(new ActivateWarehouseCommand(wh.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(WarehouseStatus.Active, wh.Status);

        // Activate Active -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await activate.Handle(new ActivateWarehouseCommand(wh.Id, "u2"), CancellationToken.None)).Status);

        // Deactivate with active locations -> Conflict
        _locQuery.Setup(r => r.AnyActiveLocationInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await deactivate.Handle(new DeactivateWarehouseCommand(wh.Id, "u2"), CancellationToken.None)).Status);

        // Deactivate without active locations -> Inactive
        _locQuery.Setup(r => r.AnyActiveLocationInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.IsTrue((await deactivate.Handle(new DeactivateWarehouseCommand(wh.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(WarehouseStatus.Inactive, wh.Status);

        // Delete Inactive -> Conflict (only Draft or Archived allowed)
        Assert.AreEqual(ResultStatus.Conflict, (await delete.Handle(new DeleteWarehouseCommand(wh.Id), CancellationToken.None)).Status);

        // Archive with non-archived locations -> Conflict
        _locQuery.Setup(r => r.AnyNonArchivedLocationInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await archive.Handle(new ArchiveWarehouseCommand(wh.Id, "u2"), CancellationToken.None)).Status);

        // Archive with active employees -> Conflict
        _locQuery.Setup(r => r.AnyNonArchivedLocationInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _empQuery.Setup(r => r.AnyActiveEmployeeInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await archive.Handle(new ArchiveWarehouseCommand(wh.Id, "u2"), CancellationToken.None)).Status);

        // Archive succeeds
        _empQuery.Setup(r => r.AnyActiveEmployeeInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.IsTrue((await archive.Handle(new ArchiveWarehouseCommand(wh.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(WarehouseStatus.Archived, wh.Status);

        // Restore Archived -> Draft
        Assert.IsTrue((await restore.Handle(new RestoreWarehouseCommand(wh.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(WarehouseStatus.Draft, wh.Status);

        // Restore Draft -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await restore.Handle(new RestoreWarehouseCommand(wh.Id, "u2"), CancellationToken.None)).Status);

        // Delete Draft with existing locations -> Conflict
        _locQuery.Setup(r => r.AnyLocationInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await delete.Handle(new DeleteWarehouseCommand(wh.Id), CancellationToken.None)).Status);

        // Delete Draft with existing employees -> Conflict
        _locQuery.Setup(r => r.AnyLocationInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _empQuery.Setup(r => r.AnyEmployeeInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await delete.Handle(new DeleteWarehouseCommand(wh.Id), CancellationToken.None)).Status);

        // Delete Draft succeeds
        _empQuery.Setup(r => r.AnyEmployeeInWarehouseAsync(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.IsTrue((await delete.Handle(new DeleteWarehouseCommand(wh.Id), CancellationToken.None)).IsSuccess);
        _whCmd.Verify(r => r.Remove(wh), Times.Once);
    }

    [TestMethod]
    public async Task WarehouseQueryHandlers_ShouldReturnExpectedResults()
    {
        var wh = WarehouseTestData.CreateWarehouse("Main WH", "WH-01");
        _whQuery.Setup(r => r.Warehouses(It.IsAny<CancellationToken>())).ReturnsAsync([wh]);
        _whQuery.Setup(r => r.FindWarehouseById(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(wh);
        _whQuery.Setup(r => r.FindWarehouseByName("Main WH", It.IsAny<CancellationToken>())).ReturnsAsync(wh);
        _whQuery.Setup(r => r.FindWarehouseByCode("WH-01", It.IsAny<CancellationToken>())).ReturnsAsync(wh);

        Assert.HasCount(1, (await new GetWarehousesHandler(_whQuery.Object).Handle(new GetWarehousesQuery(), CancellationToken.None)).Value);
        Assert.IsTrue((await new GetWarehouseByIdHandler(_whQuery.Object).Handle(new GetWarehouseByIdQuery(wh.Id), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, (await new GetWarehouseByIdHandler(_whQuery.Object).Handle(new GetWarehouseByIdQuery(Guid.NewGuid()), CancellationToken.None)).Status);
        Assert.IsTrue((await new GetWarehouseByNameHandler(_whQuery.Object).Handle(new GetWarehouseByNameQuery("  Main WH  "), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await new GetWarehouseByCodeHandler(_whQuery.Object).Handle(new GetWarehouseByCodeQuery(" wh-01 "), CancellationToken.None)).IsSuccess);
    }
}
