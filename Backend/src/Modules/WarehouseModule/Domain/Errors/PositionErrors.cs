using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Errors;

public static class PositionErrors
{
    public static DomainException InvalidName() =>
        CommonErrors.InvalidString(
            "Warehouse role name",
            PositionValidator.NameMinLength,
            PositionValidator.NameMaxLength);

    public static DomainException InvalidStatusTransition() =>
        new("The warehouse position status cannot be changed from its current state.");

    public static DomainException RoleArchived() =>
        new("Archived warehouse position cannot be modified.");

    public static DomainException InvalidCreatedBy()
        => new("Position.InvalidCreatedBy, Created by is required.");

    public static DomainException InvalidUpdatedBy()
        => new("Position.InvalidUpdatedBy, Updated by is required.");


    public static DomainException NameAlreadyExists()
        => new("Position.NameAlreadyExists, Position name already exists.");

}
