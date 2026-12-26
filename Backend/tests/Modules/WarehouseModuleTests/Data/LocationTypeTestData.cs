using WarehouseModule.Domain.Entities;

namespace WarehouseModuleTests.Data;

public static class LocationTypeTestData
{
    public static readonly string ValidCreatorId = Guid.NewGuid().ToString();
    public static readonly string ValidUpdaterId = Guid.NewGuid().ToString();

    public const string ValidName = "Aisle";

    public static LocationType CreateLocationType(
        string name = ValidName,
        bool canStoreStock = true,
        string? createdById = null)
    {
        return new LocationType(
            name: name,
            canStoreStock: canStoreStock,
            createdById: createdById ?? ValidCreatorId);
    }

    public static LocationType CreateActiveLocationType()
    {
        var type = CreateLocationType();
        type.Activate(ValidUpdaterId);
        return type;
    }

    public static LocationType CreateArchivedLocationType()
    {
        var type = CreateLocationType();
        type.Archive(ValidUpdaterId);
        return type;
    }
}
