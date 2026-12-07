using FluentValidation.Results;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;

namespace UserModule.Application.Common.Errors;

public static class ShowErrors
{
    public static OpreationResult Show(ValidationResult validationResult)
    {
        if (validationResult.IsValid)
            throw new ArgumentException(
                "Cannot convert a successful validation result to a failure result.");

        var errors = validationResult.Errors.Select(error => error.ErrorMessage).ToArray();

        return OpreationResult.Failure(EnOpreationResults.Failed, errors);
    }
    public static OpreationResult<T> Show<T>(ValidationResult validationResult)
    {
        if (validationResult.IsValid)
            throw new ArgumentException(
                "Cannot convert a successful validation result to a failure result.");

        var errors = validationResult.Errors.Select(error => error.ErrorMessage).ToArray();

        return OpreationResult<T>.Failure(EnOpreationResults.Failed, errors);
    }
}