using System;

namespace UserModule.Domain.Validations;

public static class StringValidations
{
    public static bool IsValidLength(
            string? value,
            int minLength,
            int maxLength)
    {
        return !string.IsNullOrWhiteSpace(value)
            && value.Length >= minLength
            && value.Length <= maxLength;
    }
}
