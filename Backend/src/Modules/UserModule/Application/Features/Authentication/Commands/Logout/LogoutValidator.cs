using FluentValidation;

namespace UserModule.Application.Features.Authentication.Commands.Logout;

public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.Dto)
            .NotNull().WithMessage("Request body is required");

        RuleFor(x => x.Dto.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required")
            .When(x => x.Dto is not null);
    }
}
