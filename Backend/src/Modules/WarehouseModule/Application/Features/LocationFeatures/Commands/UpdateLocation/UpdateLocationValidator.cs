using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.UpdateLocation;

public class UpdateLocationValidator : AbstractValidator<UpdateLocationCommand>
{
    public UpdateLocationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");

        RuleFor(x => x.DTO)
            .NotNull()
            .WithMessage("Location data is required.");

        When(x => x.DTO is not null, () =>
        {
            RuleFor(x => x.DTO.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Location Name is required.")
                .Must(LocationValidator.IsNameValid)
                .WithMessage($"Location Name must be between {LocationValidator.NameMinLength} and {LocationValidator.NameMaxLength} characters.");

            RuleFor(x => x.DTO.LocationPurpose)
                .IsInEnum()
                .WithMessage("Invalid Location Purpose.");
        });
    }
}
