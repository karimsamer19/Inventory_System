using System;
using UserModule.Domain.Errors;

namespace UserModule.Domain.Validations;

public static class CommonValidations
{
    public static string ValidateTitle(string? title, int TitleMinLength, int TitleMaxLength)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw CommonErrors.NullParameter();


        var TrimedTitle = title.Trim();
        if (!StringValidations.IsValidLength(TrimedTitle, TitleMinLength, TitleMaxLength))
            throw CommonErrors.InvalidString(TrimedTitle, TitleMinLength, TitleMaxLength);

        return TrimedTitle;
    }

    public static string ValidateDescription(string? description, int DescriptionMinLength, int DescriptionMaxLength)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw CommonErrors.NullParameter();

        var trimedDescription = description.Trim();
        if (!StringValidations.IsValidLength(trimedDescription, DescriptionMinLength, DescriptionMaxLength))
            throw CommonErrors.InvalidString(trimedDescription, DescriptionMinLength, DescriptionMaxLength);

        return trimedDescription;
    }
}
