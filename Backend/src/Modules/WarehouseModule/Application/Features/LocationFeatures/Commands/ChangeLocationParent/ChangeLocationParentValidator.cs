using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationParent;

public class ChangeLocationParentValidator : AbstractValidator<ChangeLocationParentCommand>
{
    public ChangeLocationParentValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Id is required.");

        RuleFor(x => x.ParentLocationId)
            .Must(LocationValidator.IsParentLocationIdValid)
            .WithMessage("Parent Location Id cannot be empty.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
