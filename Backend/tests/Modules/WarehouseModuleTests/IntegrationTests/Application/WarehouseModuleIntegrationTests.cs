using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Requests;
using WarehouseModule.Application.DTOs.PositionDTOs.Requests;
using WarehouseModule.Application.DTOs.WarehouseDTOs;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Requests;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.AssignEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.ChangeEmployeePosition;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.DeleteEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.EndEmployeeAssignment;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.ExtendEmployeeAssignment;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.ReactivateEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.SuspendEmployee;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ActivateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ArchiveLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationParent;
using WarehouseModule.Application.Features.LocationFeatures.Commands.CreateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.DeactivateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.DeleteLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.RestoreLocation;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ActivateLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.AddAllowedChildToLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.CreateLocationType;
using WarehouseModule.Application.Features.PositionFeatures.Commands.Create;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.ActivateWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.CreateWarehouse;
using WarehouseModule.Application.Interfaces.Contracts;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;
using WarehouseModule.Infrastructure.Persistence;
using WarehouseModule.Infrastructure.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Infrastructure.Persistence.UnitOfWork;
using WarehouseModuleTests.Data;
using WarehouseModuleTests.IntegrationTests.Fixtures;

namespace WarehouseModuleTests.IntegrationTests.Application;

[TestClass]
public class WarehouseModuleIntegrationTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddDbContext<WarehouseDbContext>(opt => opt.UseNpgsql(WarehouseAssemblyFixture.ConnectionString));
        services.AddScoped<IWarehouseCommandRepository, WarehouseCommandRepository>();
        services.AddScoped<IWarehouseQueryRepository, WarehouseQueryRepository>();
        services.AddScoped<ILocationCommandRepository, LocationCommandRepository>();
        services.AddScoped<ILocationQueryRepository, LocationQueryRepository>();
        services.AddScoped<ILocationTypeCommandRepository, LocationTypeCommandRepository>();
        services.AddScoped<ILocationTypeQueryRepository, LocationTypeQueryRepository>();
        services.AddScoped<IPositionCommandRepository, PositionCommandRepository>();
        services.AddScoped<IPositionQueryRepository, PositionQueryRepository>();
        services.AddScoped<IEmployeeCommandRepository, EmployeeCommandRepository>();
        services.AddScoped<IEmployeeQueryRepository, EmployeeQueryRepository>();
        services.AddScoped<ICommitChanges, CommitChanges>();
        services.AddScoped<ILocationStockChecker, TemporaryLocationStockChecker>();
        return services.BuildServiceProvider();
    }

    private static string Unique(string prefix) => $"{prefix}_{Guid.NewGuid():N}"[..Math.Min(prefix.Length + 9, 28)];

    [TestMethod]
    public async Task WarehouseLocationHierarchyWorkflow_WithRealPostgres_ShouldEnforceTypeRulesCycleAndLifecycle()
    {
        await using var sp = BuildProvider();
        Guid whId, zoneTypeId, rackTypeId, zoneId, rackId;

        // 1. Create Warehouse and LocationTypes
        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var uow = s.GetRequiredService<ICommitChanges>();

            var whRes = await new CreateWarehouseHandler(
                    s.GetRequiredService<IWarehouseCommandRepository>(),
                    s.GetRequiredService<IWarehouseQueryRepository>(), uow)
                .Handle(new CreateWarehouseCommand("u1", new CreateWarehouseRequest(
                    Unique("MainWh"), Unique("MW"), new AddressDto("10 St", "Cairo", "Cairo", "Egypt", "11511"))), CancellationToken.None);
            Assert.AreEqual(ResultStatus.Created, whRes.Status);
            whId = whRes.Value.Id;

            await new ActivateWarehouseHandler(s.GetRequiredService<IWarehouseQueryRepository>(), uow)
                .Handle(new ActivateWarehouseCommand(whId, "u1"), CancellationToken.None);

            var createLt = new CreateLocationTypeHandler(uow, s.GetRequiredService<ILocationTypeQueryRepository>(), s.GetRequiredService<ILocationTypeCommandRepository>());
            var activateLt = new ActivateLocationTypeHandler(s.GetRequiredService<ILocationTypeQueryRepository>(), uow);

            zoneTypeId = (await createLt.Handle(new CreateLocationTypeCommand("u1", new CreateLocationTypeRequest(Unique("ZoneT"), false)), CancellationToken.None)).Value.Id;
            rackTypeId = (await createLt.Handle(new CreateLocationTypeCommand("u1", new CreateLocationTypeRequest(Unique("RackT"), true)), CancellationToken.None)).Value.Id;

            await activateLt.Handle(new ActivateLocationTypeCommand(zoneTypeId, "u1"), CancellationToken.None);
            await activateLt.Handle(new ActivateLocationTypeCommand(rackTypeId, "u1"), CancellationToken.None);
        }

        // 2. Create root Zone; attempt Rack under Zone BEFORE rule -> Conflict; add rule -> Created
        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var uow = s.GetRequiredService<ICommitChanges>();
            var createLoc = new CreateLocationHandler(
                s.GetRequiredService<ILocationCommandRepository>(),
                s.GetRequiredService<ILocationQueryRepository>(),
                s.GetRequiredService<IWarehouseQueryRepository>(),
                s.GetRequiredService<ILocationTypeQueryRepository>(), uow);

            var zoneRes = await createLoc.Handle(
                new CreateLocationCommand("u1", new CreateLocationRequest(Unique("Z1"), Unique("ZC1"), whId, zoneTypeId, LocationPurpose.Staging, null)),
                CancellationToken.None);
            Assert.AreEqual(ResultStatus.Created, zoneRes.Status);
            zoneId = zoneRes.Value.Id;

            var rackReq = new CreateLocationRequest(Unique("R1"), Unique("RC1"), whId, rackTypeId, LocationPurpose.Storage, zoneId);
            var blocked = await createLoc.Handle(new CreateLocationCommand("u1", rackReq), CancellationToken.None);
            Assert.AreEqual(ResultStatus.Conflict, blocked.Status);

            var addRule = new AddAllowedChildToLocationTypeHandler(s.GetRequiredService<ILocationTypeQueryRepository>(), uow);
            Assert.IsTrue((await addRule.Handle(new AddAllowedChildToLocationTypeCommand(zoneTypeId, rackTypeId, "u1"), CancellationToken.None)).IsSuccess);

            // Reverse rule rack -> zone must be blocked as cycle!
            Assert.AreEqual(ResultStatus.Conflict, (await addRule.Handle(new AddAllowedChildToLocationTypeCommand(rackTypeId, zoneTypeId, "u1"), CancellationToken.None)).Status);

            var rackRes = await createLoc.Handle(new CreateLocationCommand("u1", rackReq), CancellationToken.None);
            Assert.AreEqual(ResultStatus.Created, rackRes.Status);
            rackId = rackRes.Value.Id;
        }

        // 3. Prevent circular parent (zone under rack) & enforce parent-child activation/deactivation/archive/restore/delete
        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var uow = s.GetRequiredService<ICommitChanges>();
            var locQuery = s.GetRequiredService<ILocationQueryRepository>();
            var locCmd = s.GetRequiredService<ILocationCommandRepository>();
            var ltQuery = s.GetRequiredService<ILocationTypeQueryRepository>();
            var stock = s.GetRequiredService<ILocationStockChecker>();

            var changeParent = new ChangeLocationParentHandler(locQuery, ltQuery, uow);
            Assert.AreEqual(ResultStatus.Conflict, (await changeParent.Handle(new ChangeLocationParentCommand(zoneId, rackId, "u2"), CancellationToken.None)).Status);

            var activate = new ActivateLocationHandler(
                locQuery,
                s.GetRequiredService<IWarehouseQueryRepository>(),
                uow);
            var deactivate = new DeactivateLocationHandler(locQuery, uow);
            var archive = new ArchiveLocationHandler(locQuery, stock, uow);
            var restore = new RestoreLocationHandler(locQuery, uow);
            var delete = new DeleteLocationHandler(locCmd, locQuery, stock, uow);

            // Child cannot activate before parent
            Assert.AreEqual(ResultStatus.Conflict, (await activate.Handle(new ActivateLocationCommand(rackId, "u2"), CancellationToken.None)).Status);
            Assert.IsTrue((await activate.Handle(new ActivateLocationCommand(zoneId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await activate.Handle(new ActivateLocationCommand(rackId, "u2"), CancellationToken.None)).IsSuccess);

            // Parent cannot deactivate while child is active
            Assert.AreEqual(ResultStatus.Conflict, (await deactivate.Handle(new DeactivateLocationCommand(zoneId, "u2"), CancellationToken.None)).Status);
            Assert.IsTrue((await deactivate.Handle(new DeactivateLocationCommand(rackId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await deactivate.Handle(new DeactivateLocationCommand(zoneId, "u2"), CancellationToken.None)).IsSuccess);

            // Archive child then parent, restore parent then child, delete child then parent
            Assert.IsTrue((await archive.Handle(new ArchiveLocationCommand(rackId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await archive.Handle(new ArchiveLocationCommand(zoneId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await restore.Handle(new RestoreLocationCommand(zoneId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await restore.Handle(new RestoreLocationCommand(rackId, "u2"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await delete.Handle(new DeleteLocationCommand(rackId), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await delete.Handle(new DeleteLocationCommand(zoneId), CancellationToken.None)).IsSuccess);
        }
    }

    [TestMethod]
    public async Task EmployeeAssignmentWorkflow_WithRealPostgres_ShouldPersistAllStateTransitions()
    {
        await using var sp = BuildProvider();
        Guid whId, pos1Id, pos2Id, empId;
        var userId = Unique("empUser");
        var initialEnd = DateTime.UtcNow.AddDays(15);

        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var uow = s.GetRequiredService<ICommitChanges>();

            whId = (await new CreateWarehouseHandler(
                    s.GetRequiredService<IWarehouseCommandRepository>(),
                    s.GetRequiredService<IWarehouseQueryRepository>(), uow)
                .Handle(new CreateWarehouseCommand("u1", new CreateWarehouseRequest(
                    Unique("EmpFlowWh"), Unique("EFW"), new AddressDto("1 St", "Cairo", "Cairo", "Egypt", "11511"))), CancellationToken.None)).Value.Id;

            var createPos = new CreatePositionHandler(s.GetRequiredService<IPositionCommandRepository>(), s.GetRequiredService<IPositionQueryRepository>(), uow);
            pos1Id = (await createPos.Handle(new CreatePositionCommand("u1", new CreatePositionRequest(Unique("Picker"))), CancellationToken.None)).Value.Id;
            pos2Id = (await createPos.Handle(new CreatePositionCommand("u1", new CreatePositionRequest(Unique("Lead"))), CancellationToken.None)).Value.Id;
        }

        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var uow = s.GetRequiredService<ICommitChanges>();
            var assign = new AssignEmployeeHandler(
                s.GetRequiredService<IEmployeeCommandRepository>(),
                s.GetRequiredService<IEmployeeQueryRepository>(),
                s.GetRequiredService<IWarehouseQueryRepository>(),
                s.GetRequiredService<IPositionQueryRepository>(), uow);

            var res = await assign.Handle(new AssignEmployeeCommand("admin", new AssignEmployeeRequest(userId, whId, pos1Id, initialEnd)), CancellationToken.None);
            Assert.AreEqual(ResultStatus.Created, res.Status);
            empId = res.Value.Id;

            // Duplicate active assignment rejected
            var dup = await assign.Handle(new AssignEmployeeCommand("admin", new AssignEmployeeRequest(userId, whId, pos1Id, initialEnd)), CancellationToken.None);
            Assert.AreEqual(ResultStatus.Conflict, dup.Status);
        }

        using (var scope = sp.CreateScope())
        {
            var s = scope.ServiceProvider;
            var uow = s.GetRequiredService<ICommitChanges>();
            var empQuery = s.GetRequiredService<IEmployeeQueryRepository>();
            var empCmd = s.GetRequiredService<IEmployeeCommandRepository>();
            var posQuery = s.GetRequiredService<IPositionQueryRepository>();

            Assert.IsTrue((await new ChangeEmployeePositionHandler(empQuery, posQuery, uow).Handle(new ChangeEmployeePositionCommand(empId, pos2Id, "admin"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new SuspendEmployeeHandler(empQuery, uow).Handle(new SuspendEmployeeCommand(empId, "admin"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new ReactivateEmployeeHandler(empQuery, uow).Handle(new ReactivateEmployeeCommand(empId, "admin"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new ExtendEmployeeAssignmentHandler(empQuery, uow).Handle(new ExtendEmployeeAssignmentCommand(empId, initialEnd.AddDays(30), "admin"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new EndEmployeeAssignmentHandler(empQuery, uow).Handle(new EndEmployeeAssignmentCommand(empId, "admin"), CancellationToken.None)).IsSuccess);
            Assert.IsTrue((await new DeleteEmployeeHandler(empCmd, empQuery, uow).Handle(new DeleteEmployeeCommand(empId), CancellationToken.None)).IsSuccess);
        }

        using (var scope = sp.CreateScope())
        {
            Assert.IsNull(await scope.ServiceProvider.GetRequiredService<IEmployeeQueryRepository>().FindEmployeeById(empId, CancellationToken.None));
        }
    }

    [TestMethod]
    public async Task FindEmployeeByUserId_WithEndedAndCurrentAssignments_ShouldReturnCurrentAssignment()
    {
        await using var sp = BuildProvider();
        var userId = Unique("employee");
        var endedWarehouse = WarehouseTestData.CreateWarehouse(
            name: Unique("EndedWarehouse"),
            code: Unique("EndedCode"));
        var currentWarehouse = WarehouseTestData.CreateWarehouse(
            name: Unique("CurrentWarehouse"),
            code: Unique("CurrentCode"));
        var endedPosition = WarehousePositionTestData.CreatePosition(Unique("EndedPosition"));
        var currentPosition = WarehousePositionTestData.CreatePosition(Unique("CurrentPosition"));
        var endedEmployee = new Employee(
            userId,
            endedWarehouse.Id,
            endedPosition.Id,
            "admin",
            DateTime.UtcNow.AddDays(30));
        endedEmployee.EndAssignment("admin");
        var currentEmployee = new Employee(
            userId,
            currentWarehouse.Id,
            currentPosition.Id,
            "admin",
            DateTime.UtcNow.AddDays(30));

        using (var scope = sp.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<WarehouseDbContext>();
            context.AddRange(
                endedWarehouse,
                currentWarehouse,
                endedPosition,
                currentPosition,
                endedEmployee,
                currentEmployee);
            await context.SaveChangesAsync();
        }

        using (var scope = sp.CreateScope())
        {
            var employees = scope.ServiceProvider.GetRequiredService<IEmployeeQueryRepository>();
            var found = await employees.FindEmployeeByUserId(userId, CancellationToken.None);

            Assert.IsNotNull(found);
            Assert.AreEqual(currentEmployee.Id, found.Id);
        }
    }
}
