using WarehouseModule.Domain.Entities;

namespace WarehouseModuleTests.Data;

public static class WarehouseEmployeeTestData
{
    public static readonly string ValidUserId = Guid.NewGuid().ToString();
    public static readonly string ValidAssignedById = Guid.NewGuid().ToString();
    public static readonly string ValidUpdaterId = Guid.NewGuid().ToString();
    public static readonly Guid ValidWarehouseId = Guid.NewGuid();
    public static readonly Guid ValidPositionId = Guid.NewGuid();

    public static WarehouseEmployee CreateEmployee(
        string? userId = null,
        Guid? warehouseId = null,
        Guid? positionId = null,
        string? assignedById = null,
        DateTime? endAt = null)
    {
        return new WarehouseEmployee(
            userId: userId ?? ValidUserId,
            warehouseId: warehouseId ?? ValidWarehouseId,
            warehouseRoleId: positionId ?? ValidPositionId,
            assignedById: assignedById ?? ValidAssignedById,
            endAt: endAt);
    }
}
