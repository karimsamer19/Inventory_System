using Ardalis.Result;

namespace WarehouseModule.Application.Common.Errors;

public static class EmployeeErrors
{
    public static Result EmployeeNotFound(Guid id) =>
        Result.NotFound($"Employee with Id:{id} Not Found :(");

    public static Result EmployeeNotFoundByUserId(string userId) =>
        Result.NotFound($"Employee with UserId:{userId} Not Found :(");

    public static Result WarehouseNotFound(Guid warehouseId) =>
        Result.NotFound($"Warehouse with Id:{warehouseId} Not Found :(");

    public static Result WarehouseArchived(Guid warehouseId) =>
        Result.Conflict($"Warehouse with Id:{warehouseId} is Archived", "Cannot assign employee to an archived warehouse");

    public static Result PositionNotFound(Guid positionId) =>
        Result.NotFound($"Position with Id:{positionId} Not Found :(");

    public static Result PositionNotActive(Guid positionId) =>
        Result.Conflict($"Position with Id:{positionId} is not Active", "Position must be active");

    public static Result EmployeeAlreadyAssignedToWarehouse(string userId, Guid warehouseId) =>
        Result.Conflict($"User:{userId} already has an active or suspended assignment in Warehouse:{warehouseId}");

    public static Result AssignmentAlreadyEnded(Guid id) =>
        Result.Conflict($"Employee assignment with Id:{id} has already ended");

    public static Result AssignmentExpired(Guid id) =>
        Result.Conflict($"Employee assignment with Id:{id} has expired", "Cannot reactivate an expired assignment");

    public static Result EmployeeAlreadySuspended(Guid id) =>
        Result.Conflict($"Employee with Id:{id} is already suspended");

    public static Result EmployeeNotSuspended(Guid id) =>
        Result.Conflict($"Employee with Id:{id} is not suspended", "Only suspended employees can be reactivated");

    public static Result EmployeeNotActive(Guid id) =>
        Result.Conflict($"Employee with Id:{id} is not active", "Only active employees can be suspended");

    public static Result CannotExtendWithoutEndDate(Guid id) =>
        Result.Conflict($"Employee assignment with Id:{id} has no end date", "Only assignments with an end date can be extended");

    public static Result InvalidNewEndDate(DateTime newEndAt, DateTime currentEndAt) =>
        Result.Conflict($"New end date ({newEndAt:O}) must be later than current end date ({currentEndAt:O})");

    public static Result CannotDeleteActiveEmployee(Guid id) =>
        Result.Conflict($"Employee with Id:{id} is Active", "Cannot delete an active employee assignment");
}
