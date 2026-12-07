using FluentValidation;
namespace UserModule.Application.Features.Authentication.Commands.TokenRefresh;

public class RefreshTokenValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenValidator()
    {
        RuleFor(x => x.refreshTokenDto)
            .NotEmpty()
            .WithMessage("Refresh token is required.");
    }
}
