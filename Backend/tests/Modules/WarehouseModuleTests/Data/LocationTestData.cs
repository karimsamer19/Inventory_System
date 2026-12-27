using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModuleTests.Data;

public static class WarehouseLocationTestData
{
    public static readonly string ValidCreatorId = Guid.NewGuid().ToString();
    public static readonly string ValidUpdaterId = Guid.NewGuid().ToString();
    public static readonly Guid ValidWarehouseId = Guid.NewGuid();
    public static readonly Guid ValidLocationTypeId = Guid.NewGuid();
    public static readonly Guid ValidParentLocationId = Guid.NewGuid();

    public const string ValidName = "Zone A";
    public const string ValidCode = "zone-a";
    public const string ExpectedCode = "ZONE-A";

    public static Location CreateLocation(
        string name = ValidName,
        string code = ValidCode,
        Guid? warehouseId = null,
        Guid? locationTypeId = null,
        LocationPurpose locationPurpose = LocationPurpose.Storage,
        string? createdById = null,
        Guid? parentLocationId = null)
    {
        return new Location(
            name: name,
            code: code,
            warehouseId: warehouseId ?? ValidWarehouseId,
            locationTypeId: locationTypeId ?? ValidLocationTypeId,
            locationPurpose: locationPurpose,
            createdById: createdById ?? ValidCreatorId,
            parentLocationId: parentLocationId);
    }

    public static Location CreateActiveLocation()
    {
        var location = CreateLocation();
        location.Activate(ValidUpdaterId);
        return location;
    }

    public static Location CreateArchivedLocation()
    {
        var location = CreateLocation();
        location.Archive(ValidUpdaterId);
        return location;
    }
}
