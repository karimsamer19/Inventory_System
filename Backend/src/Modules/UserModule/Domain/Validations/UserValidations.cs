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
}