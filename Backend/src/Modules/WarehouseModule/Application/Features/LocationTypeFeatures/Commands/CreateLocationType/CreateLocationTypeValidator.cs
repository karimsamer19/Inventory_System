using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.CreateLocationType;

public class CreateLocationTypeValidator : AbstractValidator<CreateLocationTypeCommand>
{
    public CreateLocationTypeValidator()
    {
        RuleFor(x => x.CreatedBy)
            .NotEmpty()
            .WithMessage("CreatedBy is required.");

        RuleFor(x => x.DTO)
            .NotNull()
            .WithMessage("Location Type data is required.");

        When(x => x.DTO is not null, () =>
        {
            RuleFor(x => x.DTO.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Location Type Name is required.")
                .Must(LocationTypeValidator.IsNameValid)
                .WithMessage($"Location Type Name must be between {LocationTypeValidator.NameMinLength} and {LocationTypeValidator.NameMaxLength} characters.");
        });
    }
}
