namespace WarehouseModule.Application.DTOs.EmployeeDTOs.Requests;

public record AssignEmployeeRequest(
    string UserId,
    Guid WarehouseId,
    Guid WarehousePositionId,
    DateTime? EndAt = null
);
