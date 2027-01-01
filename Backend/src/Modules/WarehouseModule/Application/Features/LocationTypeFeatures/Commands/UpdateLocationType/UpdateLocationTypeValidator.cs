using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.UpdateLocationType;

public class UpdateLocationTypeValidator : AbstractValidator<UpdateLocationTypeCommand>
{
    public UpdateLocationTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");

        RuleFor(x => x.UpdateBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");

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
