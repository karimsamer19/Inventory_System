
using FluentValidation;

namespace UserModule.Application.Features.Authentication.Commands.Register;

public class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Dto.FirstName)
            .Must(UserValidations.IsFirstNameValid)
            .WithMessage("First name is invalid.");

        RuleFor(x => x.Dto.LastName)
            .Must(UserValidations.IsLastNameValid)
            .WithMessage("Last name is invalid.");

        RuleFor(x => x.Dto.Email)
            .Must(UserValidations.IsEmailValid)
            .WithMessage("Email is invalid.");

        RuleFor(x => x.Dto.UserName)
            .Must(UserValidations.IsUserNameValid)
            .WithMessage("Username is invalid.");

        RuleFor(x => x.Dto.Birthday)
            .Must(birthday =>
                !birthday.HasValue ||
                UserValidations.IsBirthdayValid(birthday.Value))
            .WithMessage("Birthday is invalid.");

        RuleFor(x => x.Dto.Password)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(x => x.Dto.ConfirmPassword)
            .Equal(x => x.Dto.Password)
            .WithMessage("Passwords do not match.");
    }
}
