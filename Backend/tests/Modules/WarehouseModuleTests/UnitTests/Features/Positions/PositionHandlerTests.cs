using Ardalis.Result;
using Moq;
using WarehouseModule.Application.DTOs.PositionDTOs.Requests;
using WarehouseModule.Application.Features.PositionFeatures.Commands.ActivatePosition;
using WarehouseModule.Application.Features.PositionFeatures.Commands.Create;
using WarehouseModule.Application.Features.PositionFeatures.Commands.DeactivatePosition;
using WarehouseModule.Application.Features.PositionFeatures.Commands.DeletePosition;
using WarehouseModule.Application.Features.PositionFeatures.Commands.UpdatePositionName;
using WarehouseModule.Application.Features.PositionFeatures.Queries.GetAllPositions;
using WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionById;
using WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionByName;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;
using WarehouseModuleTests.Data;

namespace WarehouseModuleTests.UnitTests.Features.Positions;

[TestClass]
public class PositionHandlerTests
{
    private Mock<IPositionQueryRepository> _posQuery = null!;
    private Mock<IPositionCommandRepository> _posCmd = null!;
    private Mock<ICommitChanges> _commit = null!;

    [TestInitialize]
    public void Setup()
    {
        _posQuery = new Mock<IPositionQueryRepository>();
        _posCmd = new Mock<IPositionCommandRepository>();
        _commit = new Mock<ICommitChanges>();
    }

    [TestMethod]
    public async Task CreateAndUpdatePositionHandlers_ShouldEnforceUniquenessAndNotFound()
    {
        var create = new CreatePositionHandler(_posCmd.Object, _posQuery.Object, _commit.Object);
        _posQuery.Setup(r => r.ExistsPositionByName("Picker", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await create.Handle(new CreatePositionCommand("u1", new CreatePositionRequest("Picker")), CancellationToken.None)).Status);

        _posQuery.Setup(r => r.ExistsPositionByName("Picker", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var created = await create.Handle(new CreatePositionCommand("u1", new CreatePositionRequest("Picker")), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Created, created.Status);
        _posCmd.Verify(r => r.AddAsync(It.IsAny<Position>(), It.IsAny<CancellationToken>()), Times.Once);

        var pos = WarehousePositionTestData.CreatePosition("Picker");
        _posQuery.Setup(r => r.FindPositionById(pos.Id, It.IsAny<CancellationToken>())).ReturnsAsync(pos);
        var update = new UpdatePositionNameHandler(_posQuery.Object, _commit.Object);
        Assert.IsTrue((await update.Handle(new UpdatePositionNameCommand(pos.Id, "u2", "Packer"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual("Packer", pos.Name);
        Assert.AreEqual(ResultStatus.NotFound, (await update.Handle(new UpdatePositionNameCommand(Guid.NewGuid(), "u2", "NewName"), CancellationToken.None)).Status);
    }

    [TestMethod]
    public async Task ActivateDeactivateDeleteAndQueryPositionHandlers_ShouldBehaveCorrectly()
    {
        var pos = WarehousePositionTestData.CreatePosition("Manager");
        _posQuery.Setup(r => r.FindPositionById(pos.Id, It.IsAny<CancellationToken>())).ReturnsAsync(pos);
        _posQuery.Setup(r => r.FindPositionByName("Manager", It.IsAny<CancellationToken>())).ReturnsAsync(pos);
        _posQuery.Setup(r => r.Positions(It.IsAny<CancellationToken>())).ReturnsAsync([pos]);

        var activate = new ActivatePositionHandler(_posQuery.Object, _commit.Object);
        var deactivate = new DeactivatePositionHandler(_posQuery.Object, _commit.Object);
        var delete = new DeletePositionHandler(_posCmd.Object, _posQuery.Object, _commit.Object);

        // Already Active -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await activate.Handle(new ActivatePositionCommand(pos.Id, "u2"), CancellationToken.None)).Status);
        // Delete Active -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await delete.Handle(new DeletePositionCommand(pos.Id), CancellationToken.None)).Status);

        // Deactivate -> Inactive
        Assert.IsTrue((await deactivate.Handle(new DeactivatePositionCommand(pos.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(PositionStatus.Inactive, pos.Status);
        // Already Inactive -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await deactivate.Handle(new DeactivatePositionCommand(pos.Id, "u2"), CancellationToken.None)).Status);

        // Delete Inactive -> Success
        Assert.IsTrue((await delete.Handle(new DeletePositionCommand(pos.Id), CancellationToken.None)).IsSuccess);
        _posCmd.Verify(r => r.Remove(pos), Times.Once);

        // Activate Inactive -> Active
        Assert.IsTrue((await activate.Handle(new ActivatePositionCommand(pos.Id, "u2"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(PositionStatus.Active, pos.Status);

        // Queries
        Assert.HasCount(1, (await new GetAllPositionsHandler(_posQuery.Object).Handle(new GetAllPositionsQuery(), CancellationToken.None)).Value);
        Assert.IsTrue((await new GetPositionByIdHandler(_posQuery.Object).Handle(new GetPositionByIdQuery(pos.Id), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await new GetPositionByNameHandler(_posQuery.Object).Handle(new GetPositionByNameQuery(" Manager "), CancellationToken.None)).IsSuccess);
    }
}
