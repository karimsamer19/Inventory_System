namespace UserModule.Domain.Errors;

public static class UserErrors

{
    public static DomainException InvalidBirthday() =>
        new($"Birthday must be More than 18 and lower than 60");
}