namespace WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;

public record EmployeeResponse(
    Guid Id,
    string UserId,
    Guid WarehouseId,
    Guid WarehousePositionId,
    string? PositionName,
    string Status,
    DateTime AssignedAt,
    DateTime? EndAt
);
