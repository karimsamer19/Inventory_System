using FluentValidation;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.ActivatePosition;

public class ActivatePositionValidator : AbstractValidator<ActivatePositionCommand>
{
    public ActivatePositionValidator()
    {
        RuleFor(x => x.PositionId)
            .NotEmpty()
            .WithMessage("Position Id is required.");

        RuleFor(x => x.UpdatedById)
            .NotEmpty()
            .WithMessage("UpdatedById is required.");
    }
}
