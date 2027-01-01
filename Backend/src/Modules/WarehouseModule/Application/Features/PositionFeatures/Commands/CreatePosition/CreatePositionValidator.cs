using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.Create;

public class CreatePositionValidator : AbstractValidator<CreatePositionCommand>
{
    public CreatePositionValidator()
    {
        RuleFor(x => x.CreatedById)
            .NotEmpty()
            .WithMessage("CreatedById is required.");

        RuleFor(x => x.DTO)
            .NotNull()
            .WithMessage("Position data is required.");

        When(x => x.DTO is not null, () =>
        {
            RuleFor(x => x.DTO.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Position Name is required.")
                .Must(PositionValidator.IsNameValid)
                .WithMessage($"Position Name must be between {PositionValidator.NameMinLength} and {PositionValidator.NameMaxLength} characters.");
        });
    }
}
