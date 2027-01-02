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
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeById;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeByUserId;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByPositionId;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByWarehouseId;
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
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByTypeId;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByWarehouseId;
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
using WarehouseModule.Application.Features.PositionFeatures.Commands.ActivatePosition;
using WarehouseModule.Application.Features.PositionFeatures.Commands.Create;
using WarehouseModule.Application.Features.PositionFeatures.Commands.DeactivatePosition;
using WarehouseModule.Application.Features.PositionFeatures.Commands.DeletePosition;
using WarehouseModule.Application.Features.PositionFeatures.Commands.UpdatePositionName;
using WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionById;
using WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionByName;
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
using WarehouseModule.Application.Features.WarehouseFeatures.Validators;
using WarehouseModule.Domain.Enums;

namespace WarehouseModuleTests.UnitTests.Application.Validators;

[TestClass]
public class WarehouseModuleValidatorTests
{
    private static AddressDto ValidAddress() => new("123 Main St", "Cairo", "Cairo", "Egypt", "11511");

    [TestMethod]
    public void AddressDtoValidator_ValidAndInvalidInputs_ShouldValidate()
    {
        var validator = new AddressDtoValidator();
        Assert.IsTrue(validator.Validate(ValidAddress()).IsValid);
        Assert.IsFalse(validator.Validate(new AddressDto("", "Cairo", "Cairo", "Egypt", "11511")).IsValid);
        Assert.IsFalse(validator.Validate(new AddressDto("A", "Cairo", "Cairo", "Egypt", "11511")).IsValid);
        Assert.IsFalse(validator.Validate(new AddressDto("123 Main", "Cairo", "Cairo", "Egypt", new string('1', 21))).IsValid);
    }

    [TestMethod]
    public void WarehouseValidators_ValidAndInvalidInputs_ShouldValidate()
    {
        var createValidator = new CreateWarehouseValidator();
        Assert.IsTrue(createValidator.Validate(new CreateWarehouseCommand("u1", new CreateWarehouseRequest("Main WH", "WH-01", ValidAddress()))).IsValid);
        Assert.IsFalse(createValidator.Validate(new CreateWarehouseCommand("", new CreateWarehouseRequest("Main WH", "WH-01", ValidAddress()))).IsValid);
        Assert.IsFalse(createValidator.Validate(new CreateWarehouseCommand("u1", null!)).IsValid);
        Assert.IsFalse(createValidator.Validate(new CreateWarehouseCommand("u1", new CreateWarehouseRequest("AB", "W", ValidAddress()))).IsValid);

        var updateValidator = new UpdateWarehouseValidator();
        Assert.IsTrue(updateValidator.Validate(new UpdateWarehouseCommand(Guid.NewGuid(), new UpdateWarehouseRequest("Updated WH"), "u1")).IsValid);
        Assert.IsFalse(updateValidator.Validate(new UpdateWarehouseCommand(Guid.Empty, null!, "")).IsValid);

        var changeAddrValidator = new ChangeWarehouseAddressValidator();
        Assert.IsTrue(changeAddrValidator.Validate(new ChangeWarehouseAddressCommand(Guid.NewGuid(), ValidAddress(), "u1")).IsValid);
        Assert.IsFalse(changeAddrValidator.Validate(new ChangeWarehouseAddressCommand(Guid.Empty, null!, "")).IsValid);

        Assert.IsTrue(new ActivateWarehouseValidator().Validate(new ActivateWarehouseCommand(Guid.NewGuid(), "u1")).IsValid);
        Assert.IsFalse(new ActivateWarehouseValidator().Validate(new ActivateWarehouseCommand(Guid.Empty, "")).IsValid);

        Assert.IsTrue(new DeactivateWarehouseValidator().Validate(new DeactivateWarehouseCommand(Guid.NewGuid(), "u1")).IsValid);
        Assert.IsFalse(new DeactivateWarehouseValidator().Validate(new DeactivateWarehouseCommand(Guid.Empty, "")).IsValid);

        Assert.IsTrue(new ArchiveWarehouseValidator().Validate(new ArchiveWarehouseCommand(Guid.NewGuid(), "u1")).IsValid);
        Assert.IsFalse(new ArchiveWarehouseValidator().Validate(new ArchiveWarehouseCommand(Guid.Empty, "")).IsValid);

        Assert.IsTrue(new RestoreWarehouseValidator().Validate(new RestoreWarehouseCommand(Guid.NewGuid(), "u1")).IsValid);
        Assert.IsFalse(new RestoreWarehouseValidator().Validate(new RestoreWarehouseCommand(Guid.Empty, "")).IsValid);

        Assert.IsTrue(new DeleteWarehouseValidator().Validate(new DeleteWarehouseCommand(Guid.NewGuid())).IsValid);
        Assert.IsFalse(new DeleteWarehouseValidator().Validate(new DeleteWarehouseCommand(Guid.Empty)).IsValid);

        Assert.IsTrue(new GetWarehouseByIdValidator().Validate(new GetWarehouseByIdQuery(Guid.NewGuid())).IsValid);
        Assert.IsFalse(new GetWarehouseByIdValidator().Validate(new GetWarehouseByIdQuery(Guid.Empty)).IsValid);
        Assert.IsTrue(new GetWarehouseByNameValidator().Validate(new GetWarehouseByNameQuery("Main WH")).IsValid);
        Assert.IsFalse(new GetWarehouseByNameValidator().Validate(new GetWarehouseByNameQuery("A")).IsValid);
        Assert.IsTrue(new GetWarehouseByCodeValidator().Validate(new GetWarehouseByCodeQuery("WH-01")).IsValid);
        Assert.IsFalse(new GetWarehouseByCodeValidator().Validate(new GetWarehouseByCodeQuery("A")).IsValid);
    }

    [TestMethod]
    public void LocationValidators_ValidAndInvalidInputs_ShouldValidate()
    {
        var createValidator = new CreateLocationValidator();
        var validDto = new CreateLocationRequest("Zone A", "ZN-A", Guid.NewGuid(), Guid.NewGuid(), LocationPurpose.Storage, null);
        Assert.IsTrue(createValidator.Validate(new CreateLocationCommand("u1", validDto)).IsValid);
        Assert.IsFalse(createValidator.Validate(new CreateLocationCommand("u1", null!)).IsValid);
        Assert.IsFalse(createValidator.Validate(new CreateLocationCommand("u1", validDto with { ParentLocationId = Guid.Empty })).IsValid);
        Assert.IsFalse(createValidator.Validate(new CreateLocationCommand("u1", validDto with { LocationPurpose = (LocationPurpose)999 })).IsValid);
        Assert.IsFalse(createValidator.Validate(new CreateLocationCommand("u1", validDto with { Name = "A", Code = "B" })).IsValid);

        var updateValidator = new UpdateLocationValidator();
        Assert.IsTrue(updateValidator.Validate(new UpdateLocationCommand(Guid.NewGuid(), new UpdateLocationRequest("Zone B", LocationPurpose.Picking), "u1")).IsValid);
        Assert.IsFalse(updateValidator.Validate(new UpdateLocationCommand(Guid.Empty, new UpdateLocationRequest("A", (LocationPurpose)99), "")).IsValid);

        var changeParentValidator = new ChangeLocationParentValidator();
        Assert.IsTrue(changeParentValidator.Validate(new ChangeLocationParentCommand(Guid.NewGuid(), null, "u1")).IsValid);
        Assert.IsFalse(changeParentValidator.Validate(new ChangeLocationParentCommand(Guid.NewGuid(), Guid.Empty, "u1")).IsValid);

        Assert.IsTrue(new ChangeLocationTypeValidator().Validate(new ChangeLocationTypeCommand(Guid.NewGuid(), Guid.NewGuid(), "u1")).IsValid);
        Assert.IsFalse(new ChangeLocationTypeValidator().Validate(new ChangeLocationTypeCommand(Guid.Empty, Guid.Empty, "")).IsValid);

        Assert.IsFalse(new ActivateLocationValidator().Validate(new ActivateLocationCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new DeactivateLocationValidator().Validate(new DeactivateLocationCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new ArchiveLocationValidator().Validate(new ArchiveLocationCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new RestoreLocationValidator().Validate(new RestoreLocationCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new DeleteLocationValidator().Validate(new DeleteLocationCommand(Guid.Empty)).IsValid);

        Assert.IsFalse(new GetLocationByIdValidator().Validate(new GetLocationByIdQuery(Guid.Empty)).IsValid);
        Assert.IsFalse(new GetLocationByNameValidator().Validate(new GetLocationByNameQuery("A")).IsValid);
        Assert.IsFalse(new GetLocationByCodeValidator().Validate(new GetLocationByCodeQuery("A")).IsValid);
        Assert.IsFalse(new GetLocationsByWarehouseIdValidator().Validate(new GetLocationsByWarehouseIdQuery(Guid.Empty)).IsValid);
        Assert.IsFalse(new GetLocationsByTypeIdValidator().Validate(new GetLocationsByTypeIdQuery(Guid.Empty)).IsValid);
        Assert.IsFalse(new GetLocationChildrenValidator().Validate(new GetLocationChildrenQuery(Guid.Empty)).IsValid);
    }

    [TestMethod]
    public void LocationTypeValidators_ValidAndInvalidInputs_ShouldValidate()
    {
        Assert.IsTrue(new CreateLocationTypeValidator().Validate(new CreateLocationTypeCommand("u1", new CreateLocationTypeRequest("Rack", true))).IsValid);
        Assert.IsFalse(new CreateLocationTypeValidator().Validate(new CreateLocationTypeCommand("u1", new CreateLocationTypeRequest("R", true))).IsValid);
        Assert.IsFalse(new CreateLocationTypeValidator().Validate(new CreateLocationTypeCommand("", null!)).IsValid);

        Assert.IsTrue(new UpdateLocationTypeValidator().Validate(new UpdateLocationTypeCommand(Guid.NewGuid(), new UpdateLocationTypeRequest("Bin"), "u1")).IsValid);
        Assert.IsFalse(new UpdateLocationTypeValidator().Validate(new UpdateLocationTypeCommand(Guid.Empty, null!, "")).IsValid);

        Assert.IsFalse(new ActivateLocationTypeValidator().Validate(new ActivateLocationTypeCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new DeactivateLocationTypeValidator().Validate(new DeactivateLocationTypeCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new ArchiveLocationTypeValidator().Validate(new ArchiveLocationTypeCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new DeleteLocationTypeValidator().Validate(new DeleteLocationTypeCommand(Guid.Empty)).IsValid);
        Assert.IsFalse(new EnableStorageStockValidator().Validate(new EnableStorageStockCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new DisableStorageStockValidator().Validate(new DisableStorageStockCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new AddAllowedChildToLocationTypeValidator().Validate(new AddAllowedChildToLocationTypeCommand(Guid.Empty, Guid.Empty, "")).IsValid);
        Assert.IsFalse(new RemoveAllowedChildToLocationTypeValidator().Validate(new RemoveAllowedChildToLocationTypeCommand(Guid.Empty, Guid.Empty, "")).IsValid);
        Assert.IsFalse(new GetLocationTypeByIdValidator().Validate(new GetLocationTypeByIdQuery(Guid.Empty)).IsValid);
        Assert.IsFalse(new GetLocationTypeByNameValidator().Validate(new GetLocationTypeByNameQuery("A")).IsValid);
    }

    [TestMethod]
    public void PositionValidators_ValidAndInvalidInputs_ShouldValidate()
    {
        Assert.IsTrue(new CreatePositionValidator().Validate(new CreatePositionCommand("u1", new CreatePositionRequest("Manager"))).IsValid);
        Assert.IsFalse(new CreatePositionValidator().Validate(new CreatePositionCommand("u1", new CreatePositionRequest("M"))).IsValid);
        Assert.IsFalse(new CreatePositionValidator().Validate(new CreatePositionCommand("", null!)).IsValid);

        Assert.IsTrue(new UpdatePositionNameValidator().Validate(new UpdatePositionNameCommand(Guid.NewGuid(), "u1", "Supervisor")).IsValid);
        Assert.IsFalse(new UpdatePositionNameValidator().Validate(new UpdatePositionNameCommand(Guid.Empty, "", "S")).IsValid);

        Assert.IsFalse(new ActivatePositionValidator().Validate(new ActivatePositionCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new DeactivatePositionValidator().Validate(new DeactivatePositionCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new DeletePositionValidator().Validate(new DeletePositionCommand(Guid.Empty)).IsValid);
        Assert.IsFalse(new GetPositionByIdValidator().Validate(new GetPositionByIdQuery(Guid.Empty)).IsValid);
        Assert.IsFalse(new GetPositionByNameValidator().Validate(new GetPositionByNameQuery("A")).IsValid);
    }

    [TestMethod]
    public void EmployeeValidators_ValidInvalidAndDateBoundaries_ShouldValidate()
    {
        var assignValidator = new AssignEmployeeValidator();
        var validDto = new AssignEmployeeRequest("user-1", Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddDays(30));
        Assert.IsTrue(assignValidator.Validate(new AssignEmployeeCommand("admin-1", validDto)).IsValid);
        Assert.IsTrue(assignValidator.Validate(new AssignEmployeeCommand("admin-1", validDto with { EndAt = null })).IsValid);
        Assert.IsFalse(assignValidator.Validate(new AssignEmployeeCommand("admin-1", validDto with { EndAt = DateTime.UtcNow.AddMinutes(-5) })).IsValid);
        Assert.IsFalse(assignValidator.Validate(new AssignEmployeeCommand("", null!)).IsValid);

        var extendValidator = new ExtendEmployeeAssignmentValidator();
        Assert.IsTrue(extendValidator.Validate(new ExtendEmployeeAssignmentCommand(Guid.NewGuid(), DateTime.UtcNow.AddDays(10), "admin-1")).IsValid);
        Assert.IsFalse(extendValidator.Validate(new ExtendEmployeeAssignmentCommand(Guid.NewGuid(), DateTime.UtcNow.AddDays(-1), "admin-1")).IsValid);

        Assert.IsFalse(new ChangeEmployeePositionValidator().Validate(new ChangeEmployeePositionCommand(Guid.Empty, Guid.Empty, "")).IsValid);
        Assert.IsFalse(new EndEmployeeAssignmentValidator().Validate(new EndEmployeeAssignmentCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new SuspendEmployeeValidator().Validate(new SuspendEmployeeCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new ReactivateEmployeeValidator().Validate(new ReactivateEmployeeCommand(Guid.Empty, "")).IsValid);
        Assert.IsFalse(new DeleteEmployeeValidator().Validate(new DeleteEmployeeCommand(Guid.Empty)).IsValid);
        Assert.IsFalse(new GetEmployeeByIdValidator().Validate(new GetEmployeeByIdQuery(Guid.Empty)).IsValid);
        Assert.IsFalse(new GetEmployeeByUserIdValidator().Validate(new GetEmployeeByUserIdQuery("")).IsValid);
        Assert.IsFalse(new GetEmployeesByWarehouseIdValidator().Validate(new GetEmployeesByWarehouseIdQuery(Guid.Empty)).IsValid);
        Assert.IsFalse(new GetEmployeesByPositionIdValidator().Validate(new GetEmployeesByPositionIdQuery(Guid.Empty)).IsValid);
    }
}
