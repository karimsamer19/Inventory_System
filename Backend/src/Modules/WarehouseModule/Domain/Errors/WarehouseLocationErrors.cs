using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Errors;

public static class WarehouseLocationErrors
{
    public static DomainException InvalidName() =>
        CommonErrors.InvalidString(
            "Location name",
            WarehouseLocationValidator.NameMinLength,
            WarehouseLocationValidator.NameMaxLength);

    public static DomainException InvalidCode() =>
        CommonErrors.InvalidString(
            "Location code",
            WarehouseLocationValidator.CodeMinLength,
            WarehouseLocationValidator.CodeMaxLength);

    public static DomainException InvalidWarehouseId() =>
        CommonErrors.InvalidId("Warehouse");

    public static DomainException InvalidLocationTypeId() =>
        CommonErrors.InvalidId("Location Type");

    public static DomainException InvalidParentLocationId() =>
        CommonErrors.InvalidId("Parent Location");

    public static DomainException SelfParentNotAllowed() =>
        new("A location cannot be its own parent.");

    public static DomainException InvalidLocationPurpose() =>
        new("The specified location purpose is invalid.");

    public static DomainException ChildAlreadyExists() =>
        new("The child location already exists under this parent.");

    public static DomainException InvalidCreatedBy() =>
        CommonErrors.InvalidId("Created By");

    public static DomainException InvalidUpdatedBy() =>
        new("UpdatedById is required.");

    public static DomainException InvalidStatusTransition() =>
        new("The location status cannot be changed from its current state.");

    public static DomainException LocationArchived() =>
        new("Archived locations cannot be modified.");
    public static DomainException DifferentWarehouse() =>
        new("Locations Has Different Warehouse.");
}
