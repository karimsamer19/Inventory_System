
namespace UserModule.Domain.Errors;

public static class RoleErrors
{
    public static DomainException InvalidString(int MinLength, int MaxLength) =>
        new($"Role title must be between {MinLength} and {MaxLength} characters.");

    public static DomainException InvalidId(Guid id) =>
        new($"Role ID cannot be empty: {id}");
    

}