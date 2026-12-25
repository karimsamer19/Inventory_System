using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Errors;

public static class LocationTypeErrors
{
    public static DomainException InvalidName() =>
        CommonErrors.InvalidString(
            "Location type name",
            LocationTypeValidator.NameMinLength,
            LocationTypeValidator.NameMaxLength);

    public static DomainException InvalidCreatedBy() =>
        CommonErrors.InvalidId("Created By");

    public static DomainException InvalidUpdatedBy() =>
        new("UpdatedById is required.");

    public static DomainException AllowedChildAlreadyExists() =>
        new("This child location type rule already exists.");

    public static DomainException AllowedChildNotFound() =>
        new("The specified child location type rule was not found.");

    public static DomainException InvalidStatusTransition() =>
        new("The location type status cannot be changed from its current state.");

    public static DomainException LocationTypeArchived() =>
        new("Archived location types cannot be modified.");
    public static DomainException CannotContainItself() =>
        new("Location type cannot contain it self.");
}
