using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Domain.Validations;

public static class WarehouseLocationValidator
{
    public const int NameMinLength = 2;
    public const int NameMaxLength = 100;

    public const int CodeMinLength = 2;
    public const int CodeMaxLength = 50;

    public static bool IsNameValid(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var value = name.Trim();
        return value.Length >= NameMinLength && value.Length <= NameMaxLength;
    }

    public static bool IsCodeValid(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        var value = code.Trim();
        return value.Length >= CodeMinLength && value.Length <= CodeMaxLength;
    }

    public static bool IsWarehouseIdValid(Guid warehouseId)
        => warehouseId != Guid.Empty;

    public static bool IsLocationTypeIdValid(Guid locationTypeId)
        => locationTypeId != Guid.Empty;

    public static bool IsParentLocationIdValid(Guid? parentLocationId)
        => parentLocationId is null || parentLocationId != Guid.Empty;

    public static bool IsPurposeValid(LocationPurpose purpose)
        => Enum.IsDefined(typeof(LocationPurpose), purpose);

    public static bool IsCreatedByValid(string? createdBy)
        => !string.IsNullOrWhiteSpace(createdBy);
}
