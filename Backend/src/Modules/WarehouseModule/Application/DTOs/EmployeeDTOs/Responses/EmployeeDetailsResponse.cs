namespace WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;

public record EmployeeDetailsResponse(
    Guid Id,
    string UserId,
    Guid WarehouseId,
    Guid WarehousePositionId,
    string? PositionName,
    string Status,
    DateTime AssignedAt,
    string AssignedById,
    DateTime? EndAt,
    DateTime? UpdatedAt,
    string? UpdatedBy
);
