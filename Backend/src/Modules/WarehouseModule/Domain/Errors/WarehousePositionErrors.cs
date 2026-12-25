using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Errors;

public static class WarehousePositionErrors
{
    public static DomainException InvalidName() =>
        CommonErrors.InvalidString(
            "Warehouse role name",
            WarehousePositionValidator.NameMinLength,
            WarehousePositionValidator.NameMaxLength);

    public static DomainException InvalidStatusTransition() =>
        new("The warehouse position status cannot be changed from its current state.");

    public static DomainException RoleArchived() =>
        new("Archived warehouse position cannot be modified.");

    public static DomainException InvalidCreatedBy()
        => new("WarehousePosition.InvalidCreatedBy, Created by is required.");

    public static DomainException InvalidUpdatedBy()
        => new("WarehousePosition.InvalidUpdatedBy, Updated by is required.");


    public static DomainException NameAlreadyExists()
        => new("WarehousePosition.NameAlreadyExists, Position name already exists.");

}
