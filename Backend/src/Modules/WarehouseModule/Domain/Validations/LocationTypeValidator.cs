namespace WarehouseModule.Domain.Validations;

public static class LocationTypeValidator
{
    public const int NameMinLength = 2;
    public const int NameMaxLength = 100;

    public static bool IsNameValid(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var value = name.Trim();
        return value.Length >= NameMinLength && value.Length <= NameMaxLength;
    }

    public static bool IsCreatedByValid(string? createdBy)
        => !string.IsNullOrWhiteSpace(createdBy);
}
