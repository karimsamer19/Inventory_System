using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.CreateLocation;

public class CreateLocationValidator : AbstractValidator<CreateLocationCommand>
{
    public CreateLocationValidator()
    {
        RuleFor(x => x.CreatedBy)
            .NotEmpty()
            .WithMessage("CreatedBy is required.");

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

            RuleFor(x => x.DTO.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Location Code is required.")
                .Must(LocationValidator.IsCodeValid)
                .WithMessage($"Location Code must be between {LocationValidator.CodeMinLength} and {LocationValidator.CodeMaxLength} characters.");

            RuleFor(x => x.DTO.WarehouseId)
                .NotEmpty()
                .WithMessage("Warehouse Id is required.");

            RuleFor(x => x.DTO.LocationTypeId)
                .NotEmpty()
                .WithMessage("Location Type Id is required.");

            RuleFor(x => x.DTO.ParentLocationId)
                .Must(LocationValidator.IsParentLocationIdValid)
                .WithMessage("Parent Location Id cannot be empty.");

            RuleFor(x => x.DTO.LocationPurpose)
                .IsInEnum()
                .WithMessage("Invalid Location Purpose.");
        });
    }
}
