using FluentValidation;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ActivateLocationType;

public class ActivateLocationTypeValidator : AbstractValidator<ActivateLocationTypeCommand>
{
    public ActivateLocationTypeValidator()
    {
        RuleFor(x => x.LocationTypeId)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");

        RuleFor(x => x.ActivatedBy)
            .NotEmpty()
            .WithMessage("ActivatedBy is required.");
    }
}
