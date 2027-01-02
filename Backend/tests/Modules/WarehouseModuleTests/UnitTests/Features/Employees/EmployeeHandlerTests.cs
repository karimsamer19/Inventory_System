using Ardalis.Result;
using Moq;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Requests;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.AssignEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.ChangeEmployeePosition;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.DeleteEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.EndEmployeeAssignment;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.ExtendEmployeeAssignment;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.ReactivateEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.SuspendEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeById;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeByUserId;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployees;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByPositionId;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByWarehouseId;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;
using WarehouseModuleTests.Data;

namespace WarehouseModuleTests.UnitTests.Features.Employees;

[TestClass]
public class EmployeeHandlerTests
{
    private Mock<IEmployeeQueryRepository> _empQuery = null!;
    private Mock<IEmployeeCommandRepository> _empCmd = null!;
    private Mock<IWarehouseQueryRepository> _whQuery = null!;
    private Mock<IPositionQueryRepository> _posQuery = null!;
    private Mock<ICommitChanges> _commit = null!;

    [TestInitialize]
    public void Setup()
    {
        _empQuery = new Mock<IEmployeeQueryRepository>();
        _empCmd = new Mock<IEmployeeCommandRepository>();
        _whQuery = new Mock<IWarehouseQueryRepository>();
        _posQuery = new Mock<IPositionQueryRepository>();
        _commit = new Mock<ICommitChanges>();
    }

    [TestMethod]
    public async Task AssignEmployeeHandler_ValidAndInvalidReferencesOrDuplicate_ShouldBehaveCorrectly()
    {
        var wh = WarehouseTestData.CreateActiveWarehouse();
        var pos = WarehousePositionTestData.CreatePosition("Operator");
        var handler = new AssignEmployeeHandler(_empCmd.Object, _empQuery.Object, _whQuery.Object, _posQuery.Object, _commit.Object);
        var req = new AssignEmployeeRequest("  user-1  ", wh.Id, pos.Id, DateTime.UtcNow.AddDays(30));

        // Warehouse not found
        Assert.AreEqual(ResultStatus.NotFound, (await handler.Handle(new AssignEmployeeCommand("admin", req), CancellationToken.None)).Status);

        // Warehouse archived
        var archivedWh = WarehouseTestData.CreateArchivedWarehouse();
        _whQuery.Setup(r => r.FindWarehouseById(archivedWh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(archivedWh);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new AssignEmployeeCommand("admin", req with { WarehouseId = archivedWh.Id }), CancellationToken.None)).Status);

        // Position inactive
        _whQuery.Setup(r => r.FindWarehouseById(wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(wh);
        var inactivePos = WarehousePositionTestData.CreatePosition("Old");
        inactivePos.Deactivate("admin");
        _posQuery.Setup(r => r.FindPositionById(inactivePos.Id, It.IsAny<CancellationToken>())).ReturnsAsync(inactivePos);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new AssignEmployeeCommand("admin", req with { WarehousePositionId = inactivePos.Id }), CancellationToken.None)).Status);

        // Duplicate active assignment
        _posQuery.Setup(r => r.FindPositionById(pos.Id, It.IsAny<CancellationToken>())).ReturnsAsync(pos);
        _empQuery.Setup(r => r.ExistsActiveAssignmentAsync("user-1", wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.AreEqual(ResultStatus.Conflict, (await handler.Handle(new AssignEmployeeCommand("admin", req), CancellationToken.None)).Status);

        // Success
        _empQuery.Setup(r => r.ExistsActiveAssignmentAsync("user-1", wh.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var created = await handler.Handle(new AssignEmployeeCommand("admin", req), CancellationToken.None);
        Assert.AreEqual(ResultStatus.Created, created.Status);
        Assert.AreEqual("user-1", created.Value.UserId);
        _empCmd.Verify(r => r.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
        _commit.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task EmployeeLifecycleHandlers_PositionSuspendReactivateExtendEndDelete_ShouldEnforceRules()
    {
        var initialEnd = DateTime.UtcNow.AddDays(10);
        var emp = WarehouseEmployeeTestData.CreateEmployee(endAt: initialEnd);
        var newPos = WarehousePositionTestData.CreatePosition("Lead");
        _empQuery.Setup(r => r.FindEmployeeById(emp.Id, It.IsAny<CancellationToken>())).ReturnsAsync(emp);
        _posQuery.Setup(r => r.FindPositionById(newPos.Id, It.IsAny<CancellationToken>())).ReturnsAsync(newPos);

        var changePos = new ChangeEmployeePositionHandler(_empQuery.Object, _posQuery.Object, _commit.Object);
        var suspend = new SuspendEmployeeHandler(_empQuery.Object, _commit.Object);
        var reactivate = new ReactivateEmployeeHandler(_empQuery.Object, _commit.Object);
        var extend = new ExtendEmployeeAssignmentHandler(_empQuery.Object, _commit.Object);
        var end = new EndEmployeeAssignmentHandler(_empQuery.Object, _commit.Object);
        var delete = new DeleteEmployeeHandler(_empCmd.Object, _empQuery.Object, _commit.Object);

        // ChangePosition -> Success
        Assert.IsTrue((await changePos.Handle(new ChangeEmployeePositionCommand(emp.Id, newPos.Id, "admin"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(newPos.Id, emp.WarehousePositionId);

        // Extend with earlier date -> Conflict; with later date -> Success
        Assert.AreEqual(ResultStatus.Conflict, (await extend.Handle(new ExtendEmployeeAssignmentCommand(emp.Id, initialEnd.AddDays(-1), "admin"), CancellationToken.None)).Status);
        var extendedEnd = initialEnd.AddDays(20);
        Assert.IsTrue((await extend.Handle(new ExtendEmployeeAssignmentCommand(emp.Id, extendedEnd, "admin"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(extendedEnd, emp.EndAt);

        // Delete Active -> Conflict
        Assert.AreEqual(ResultStatus.Conflict, (await delete.Handle(new DeleteEmployeeCommand(emp.Id), CancellationToken.None)).Status);

        // Suspend -> Suspended; Suspend again -> Conflict
        Assert.IsTrue((await suspend.Handle(new SuspendEmployeeCommand(emp.Id, "admin"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(EmployeeStatus.Suspended, emp.Status);
        Assert.AreEqual(ResultStatus.Conflict, (await suspend.Handle(new SuspendEmployeeCommand(emp.Id, "admin"), CancellationToken.None)).Status);

        // Reactivate -> Active; Reactivate again -> Conflict
        Assert.IsTrue((await reactivate.Handle(new ReactivateEmployeeCommand(emp.Id, "admin"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(EmployeeStatus.Active, emp.Status);
        Assert.AreEqual(ResultStatus.Conflict, (await reactivate.Handle(new ReactivateEmployeeCommand(emp.Id, "admin"), CancellationToken.None)).Status);

        // End assignment -> Ended; End again -> Conflict; Delete Ended -> Success
        Assert.IsTrue((await end.Handle(new EndEmployeeAssignmentCommand(emp.Id, "admin"), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(EmployeeStatus.Ended, emp.Status);
        Assert.AreEqual(ResultStatus.Conflict, (await end.Handle(new EndEmployeeAssignmentCommand(emp.Id, "admin"), CancellationToken.None)).Status);
        Assert.IsTrue((await delete.Handle(new DeleteEmployeeCommand(emp.Id), CancellationToken.None)).IsSuccess);
        _empCmd.Verify(r => r.Remove(emp), Times.Once);
    }

    [TestMethod]
    public async Task EmployeeQueryHandlers_ShouldReturnExpectedResults()
    {
        var emp = WarehouseEmployeeTestData.CreateEmployee(userId: "user-42");
        _empQuery.Setup(r => r.Employees(It.IsAny<CancellationToken>())).ReturnsAsync([emp]);
        _empQuery.Setup(r => r.FindEmployeeById(emp.Id, It.IsAny<CancellationToken>())).ReturnsAsync(emp);
        _empQuery.Setup(r => r.FindEmployeeByUserId("user-42", It.IsAny<CancellationToken>())).ReturnsAsync(emp);
        _empQuery.Setup(r => r.GetEmployeesByWarehouseId(emp.WarehouseId, It.IsAny<CancellationToken>())).ReturnsAsync([emp]);
        _empQuery.Setup(r => r.GetEmployeesByPositionId(emp.WarehousePositionId, It.IsAny<CancellationToken>())).ReturnsAsync([emp]);
        _whQuery.Setup(r => r.ExistsWarehouseById(emp.WarehouseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _posQuery.Setup(r => r.ExistsPositionById(emp.WarehousePositionId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        Assert.HasCount(1, (await new GetEmployeesHandler(_empQuery.Object).Handle(new GetEmployeesQuery(), CancellationToken.None)).Value);
        Assert.IsTrue((await new GetEmployeeByIdHandler(_empQuery.Object).Handle(new GetEmployeeByIdQuery(emp.Id), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await new GetEmployeeByUserIdHandler(_empQuery.Object).Handle(new GetEmployeeByUserIdQuery(" user-42 "), CancellationToken.None)).IsSuccess);
        Assert.IsTrue((await new GetEmployeesByWarehouseIdHandler(_empQuery.Object, _whQuery.Object).Handle(new GetEmployeesByWarehouseIdQuery(emp.WarehouseId), CancellationToken.None)).IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, (await new GetEmployeesByWarehouseIdHandler(_empQuery.Object, _whQuery.Object).Handle(new GetEmployeesByWarehouseIdQuery(Guid.NewGuid()), CancellationToken.None)).Status);
        Assert.IsTrue((await new GetEmployeesByPositionIdHandler(_empQuery.Object, _posQuery.Object).Handle(new GetEmployeesByPositionIdQuery(emp.WarehousePositionId), CancellationToken.None)).IsSuccess);
    }
}
