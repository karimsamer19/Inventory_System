namespace WarehouseModule.Domain.Errors;

public static class LocationTypeRuleErrors
{
    public static DomainException InvalidParentTypeId() =>
        CommonErrors.InvalidId("Parent Location Type");

    public static DomainException InvalidChildTypeId() =>
        CommonErrors.InvalidId("Child Location Type");

    public static DomainException InvalidStatusTransition() =>
        new("The location type rule status cannot be changed from its current state.");
}
