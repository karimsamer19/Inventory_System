namespace WarehouseModule.Domain.Validations;

public static class WarehouseValidator
{
    public const int NameMinLength = 3;
    public const int NameMaxLength = 100;

    public const int CodeMinLength = 2;
    public const int CodeMaxLength = 30;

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

    public static bool IsCreatedByValid(string? createdBy)
        => !string.IsNullOrWhiteSpace(createdBy);
}
