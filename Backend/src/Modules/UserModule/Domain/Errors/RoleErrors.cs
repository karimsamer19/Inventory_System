
namespace UserModule.Domain.Errors;

public static class RoleErrors
{
    public static DomainException InvalidString(int MinLength, int MaxLength) =>
        new($"Role title must be between {MinLength} and {MaxLength} characters.");

    public static DomainException InvalidId() =>
        new("Role ID cannot be empty.");
    public static DomainException PermissionNotAssigned() => new(
        "This permission is not assigned to the role.");
    public static DomainException PermissionAlreadyAssigned() => new(
       "This permission is already assigned to the role.");

}