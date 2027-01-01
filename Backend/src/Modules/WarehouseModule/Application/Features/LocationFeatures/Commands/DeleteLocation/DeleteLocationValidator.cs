using FluentValidation;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.DeleteLocation;

public class DeleteLocationValidator : AbstractValidator<DeleteLocationCommand>
{
    public DeleteLocationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Id is required.");
    }
}
