namespace UserModule.Domain.Errors;

public static class UserErrors

{
    public static DomainException InvalidBirthday() =>
        new($"Birthday must be More than 18 and lower than 60");

    public static DomainException InvalidFirstName(int minLength, int maxLength) =>
        new($"First name must be between {minLength} and {maxLength} characters.");

    public static DomainException InvalidLastName(int minLength, int maxLength) =>
        new($"Last name must be between {minLength} and {maxLength} characters.");
    public static DomainException InvalidEmail() =>
        new($"Email is not valid.");

    public static DomainException InvalidUserName(int minLength, int maxLength) =>
        new($"User name must be between {minLength} and {maxLength} characters and can only contain letters, digits, underscores, hyphens, and periods.");
    public static DomainException InvalidRoleId(Guid roleId) =>
        new($"Invalid Role ID: {roleId}");
}