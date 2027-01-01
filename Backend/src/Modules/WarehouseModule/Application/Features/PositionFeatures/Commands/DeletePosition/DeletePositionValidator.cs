using FluentValidation;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.DeletePosition;

public class DeletePositionValidator : AbstractValidator<DeletePositionCommand>
{
    public DeletePositionValidator()
    {
        RuleFor(x => x.PositionId)
            .NotEmpty()
            .WithMessage("Position Id is required.");
    }
}
