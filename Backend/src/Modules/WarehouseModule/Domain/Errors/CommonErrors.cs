namespace WarehouseModule.Domain.Errors;

public static class CommonErrors
{
    public static DomainException InvalidString(
        string propertyName,
        int minLength,
        int maxLength)
        => new(
            $"{propertyName} must be between {minLength} and {maxLength} characters.");

    public static DomainException InvalidId(string entityName) =>
        new($"{entityName} ID is invalid.");

    public static DomainException NullParameter(string parameterName) =>
        new($"{parameterName} cannot be null.");
}
