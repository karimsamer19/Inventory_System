using System.ComponentModel.DataAnnotations;

public static class UserValidations
{
    public static bool IsBirthdayValid(DateOnly birthday)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var minimumBirthday = today.AddYears(-60);
        var maximumBirthday = today.AddYears(-18);

        return birthday > minimumBirthday &&
               birthday <= maximumBirthday;
    }
    public const int FirstNameMinLength = 2;
    public const int FirstNameMaxLength = 50;

    public const int LastNameMinLength = 2;
    public const int LastNameMaxLength = 50;

    public static bool IsFirstNameValid(string? firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return false;

        var name = firstName.Trim();

        return name.Length >= FirstNameMinLength &&
               name.Length <= FirstNameMaxLength;
    }

    public static bool IsLastNameValid(string? lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName))
            return false;

        var name = lastName.Trim();

        return name.Length >= LastNameMinLength &&
               name.Length <= LastNameMaxLength;
    }
    public const int UserNameMinLength = 3;
    public const int UserNameMaxLength = 30;

    public static bool IsEmailValid(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        return new EmailAddressAttribute().IsValid(email.Trim());
    }

    public static bool IsUserNameValid(string? userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return false;

        var name = userName.Trim();

        if (name.Length is < UserNameMinLength or > UserNameMaxLength)
            return false;

        if (name[0] == '.' || name[^1] == '.')
            return false;

        if (name.Contains(".."))
            return false;

        return name.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '.');
    }
}