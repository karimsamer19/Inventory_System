namespace WarehouseModule.Domain.Errors;

public static class WarehouseEmployeeErrors
{
    public static DomainException InvalidUserId() =>
        CommonErrors.InvalidId("User");

    public static DomainException InvalidWarehouseId() =>
        CommonErrors.InvalidId("Warehouse");

    public static DomainException InvalidWarehouseRoleId() =>
        CommonErrors.InvalidId("Warehouse Role");

    public static DomainException InvalidAssignedBy() =>
        CommonErrors.InvalidId("Assigned By");

    public static DomainException InvalidEndAt() =>
        new("End date cannot be earlier than the assigned date.");

    public static DomainException AssignmentAlreadyEnded() =>
        new("This warehouse employee assignment has already ended.");
    public static DomainException AssignmentExpired() =>
        new("This warehouse employee assignment has expired.");

    public static DomainException InvalidStatusTransition() =>
        new("The warehouse employee status cannot be changed from its current state.");
    public static DomainException InvalidUpdatedBy() =>
        new("Invalid user id.");
}
