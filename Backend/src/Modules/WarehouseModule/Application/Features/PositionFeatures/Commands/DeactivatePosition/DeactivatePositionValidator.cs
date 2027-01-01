using FluentValidation;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.DeactivatePosition;

public class DeactivatePositionValidator : AbstractValidator<DeactivatePositionCommand>
{
    public DeactivatePositionValidator()
    {
        RuleFor(x => x.PositionId)
            .NotEmpty()
            .WithMessage("Position Id is required.");

        RuleFor(x => x.UpdatedById)
            .NotEmpty()
            .WithMessage("UpdatedById is required.");
    }
}
