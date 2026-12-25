namespace WarehouseModule.Domain.Validations;

public static class LocationTypeRuleValidator
{
    public static bool IsParentTypeIdValid(Guid parentTypeId)
        => parentTypeId != Guid.Empty;

    public static bool IsChildTypeIdValid(Guid childTypeId)
        => childTypeId != Guid.Empty;
}
