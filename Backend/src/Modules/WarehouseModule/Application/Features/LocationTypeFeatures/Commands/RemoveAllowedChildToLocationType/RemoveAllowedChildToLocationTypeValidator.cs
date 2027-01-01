using FluentValidation;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.RemoveAllowedChildToLocationType;

public class RemoveAllowedChildToLocationTypeValidator : AbstractValidator<RemoveAllowedChildToLocationTypeCommand>
{
    public RemoveAllowedChildToLocationTypeValidator()
    {
        RuleFor(x => x.LocationTypeId)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");

        RuleFor(x => x.AllowedChildLocationTypeId)
            .NotEmpty()
            .WithMessage("Allowed Child Location Type Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
