using WarehouseModule.Domain.Entities;

namespace WarehouseModuleTests.Data;

public static class WarehousePositionTestData
{
    public static readonly string ValidCreatorId = Guid.NewGuid().ToString();
    public static readonly string ValidUpdaterId = Guid.NewGuid().ToString();

    public const string ValidName = "Warehouse Manager";

    public static WarehousePosition CreatePosition(
        string name = ValidName,
        string? createdById = null)
    {
        return new WarehousePosition(
            name: name,
            createdById: createdById ?? ValidCreatorId);
    }
}
