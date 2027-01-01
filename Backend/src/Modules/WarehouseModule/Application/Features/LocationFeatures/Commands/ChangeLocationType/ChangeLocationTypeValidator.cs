using FluentValidation;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationType;

public class ChangeLocationTypeValidator : AbstractValidator<ChangeLocationTypeCommand>
{
    public ChangeLocationTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Id is required.");

        RuleFor(x => x.LocationTypeId)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
