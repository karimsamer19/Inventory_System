using FluentValidation;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeactivateLocationType;

public class DeactivateLocationTypeValidator : AbstractValidator<DeactivateLocationTypeCommand>
{
    public DeactivateLocationTypeValidator()
    {
        RuleFor(x => x.LocationTypeId)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");

        RuleFor(x => x.DeactivatedBy)
            .NotEmpty()
            .WithMessage("DeactivatedBy is required.");
    }
}
