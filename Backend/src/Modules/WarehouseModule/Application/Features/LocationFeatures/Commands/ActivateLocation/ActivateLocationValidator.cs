using FluentValidation;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ActivateLocation;

public class ActivateLocationValidator : AbstractValidator<ActivateLocationCommand>
{
    public ActivateLocationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
