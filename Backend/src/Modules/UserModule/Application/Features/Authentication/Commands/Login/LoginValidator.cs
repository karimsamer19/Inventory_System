using FluentValidation;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Authentication.Commands.Login;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Dto.Identifier)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(BeValidIdentifier)
            .WithMessage("Please provide a valid email address or username.");

        RuleFor(x => x.Dto.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }

    private static bool BeValidIdentifier(string identifier)
    {
        return UserValidations.IsEmailValid(identifier) || UserValidations.IsUserNameValid(identifier);
    }
}