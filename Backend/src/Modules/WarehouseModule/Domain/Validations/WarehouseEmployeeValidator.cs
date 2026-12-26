namespace WarehouseModule.Domain.Validations;

public static class WarehouseEmployeeValidator
{
    public static bool IsUserIdValid(string? userId)
        => !string.IsNullOrWhiteSpace(userId);

    public static bool IsWarehouseIdValid(Guid warehouseId)
        => warehouseId != Guid.Empty;

    public static bool IsWarehouseRoleIdValid(Guid warehouseRoleId)
        => warehouseRoleId != Guid.Empty;

    public static bool IsAssignedByValid(string? assignedById)
        => !string.IsNullOrWhiteSpace(assignedById);

    public static bool IsEndAtValid(DateTime assignedAt, DateTime? endAt)
        => endAt is null || endAt.Value >= assignedAt;
}
