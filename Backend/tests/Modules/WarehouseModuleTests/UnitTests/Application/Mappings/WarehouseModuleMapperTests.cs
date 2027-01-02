using System.Reflection;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.WarehouseDTOs;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;
using WarehouseModuleTests.Data;

namespace WarehouseModuleTests.UnitTests.Application.Mappings;

[TestClass]
public class WarehouseModuleMapperTests
{
    [TestMethod]
    public void WarehouseMapper_ShouldMapAddressAndStatusCorrectly()
    {
        var warehouse = WarehouseTestData.CreateActiveWarehouse();

        var response = WarehouseMapper.ToWarehouseResponse(warehouse);
        var details = WarehouseMapper.ToWarehouseDetailsResponse(warehouse);

        Assert.AreEqual(warehouse.Id, response.Id);
        Assert.AreEqual(warehouse.Code, response.Code);
        Assert.AreEqual(WarehouseStatus.Active.ToString(), response.Status);
        Assert.AreEqual(warehouse.Address.Street, response.Address.Street);
        Assert.AreEqual(warehouse.Address.PostalCode, response.Address.PostalCode);
        Assert.AreEqual(warehouse.CreatedById, details.CreatedBy);
        Assert.AreEqual(warehouse.UpdatedById, details.UpdatedBy);

        var dto = new AddressDto("10 Main St", "Giza", "Giza", "Egypt", "12345");
        var address = WarehouseMapper.ToAddress(dto);
        Assert.AreEqual("10 Main St", address.Street);
    }

    [TestMethod]
    public void LocationMapper_ToLocationDetailsResponse_ShouldMapChildrenAndEnums()
    {
        var parent = WarehouseLocationTestData.CreateActiveLocation();
        var child = WarehouseLocationTestData.CreateLocation(name: "Rack 1", code: "R-1", parentLocationId: parent.Id);
        var childrenField = typeof(Location).GetField("_children", BindingFlags.Instance | BindingFlags.NonPublic)!;
        ((List<Location>)childrenField.GetValue(parent)!).Add(child);

        var details = LocationMapper.ToLocationDetailsResponse(parent);

        Assert.AreEqual(parent.Id, details.Id);
        Assert.AreEqual(LocationPurpose.Storage.ToString(), details.LocationPurpose);
        Assert.AreEqual(LocationStatus.Active.ToString(), details.Status);
        Assert.HasCount(1, details.ChildrenIds);
        Assert.AreEqual(child.Id, details.ChildrenIds.Single());
    }

    [TestMethod]
    public void LocationTypeMapper_ToLocationDetailsType_ShouldMapAllowedChildren()
    {
        var lt = LocationTypeTestData.CreateActiveLocationType();
        var childId = Guid.NewGuid();
        lt.AddAllowedChild(childId, LocationTypeTestData.ValidUpdaterId);

        var details = LocationTypeMapper.ToLocationDetailsType(lt);

        Assert.AreEqual(lt.Id, details.Id);
        Assert.AreEqual(LocationTypeStatus.Active.ToString(), details.Status);
        Assert.AreEqual(lt.CanStoreStock, details.CanStoreStock);
        Assert.HasCount(1, details.AllowedChild);
        Assert.AreEqual(childId, details.AllowedChild.Single());
    }

    [TestMethod]
    public void EmployeeMapper_ShouldHandleNullAndPopulatedPositionNavigation()
    {
        var employee = WarehouseEmployeeTestData.CreateEmployee();

        var responseWithoutNav = EmployeeMapper.ToEmployeeResponse(employee);
        Assert.IsNull(responseWithoutNav.PositionName);
        Assert.AreEqual(EmployeeStatus.Active.ToString(), responseWithoutNav.Status);

        var position = WarehousePositionTestData.CreatePosition("Picker");
        typeof(Employee).GetProperty(nameof(Employee.Position), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(employee, position);

        var details = EmployeeMapper.ToEmployeeDetailsResponse(employee);
        Assert.AreEqual("Picker", details.PositionName);
        Assert.AreEqual(employee.AssignedById, details.AssignedById);
    }

    [TestMethod]
    public void PositionMapper_ShouldMapStatusAndAuditFields()
    {
        var pos = WarehousePositionTestData.CreatePosition("Supervisor");
        pos.Deactivate(WarehousePositionTestData.ValidUpdaterId);

        var details = PositionMapper.ToPositionDetailsResponse(pos);

        Assert.AreEqual(pos.Id, details.Id);
        Assert.AreEqual("Supervisor", details.Name);
        Assert.AreEqual(PositionStatus.Inactive.ToString(), details.Status);
        Assert.AreEqual(WarehousePositionTestData.ValidUpdaterId, details.UpdatedBy);
    }
}
