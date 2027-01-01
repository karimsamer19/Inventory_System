using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.UpdatePositionName;

public class UpdatePositionNameValidator : AbstractValidator<UpdatePositionNameCommand>
{
    public UpdatePositionNameValidator()
    {
        RuleFor(x => x.PositionId)
            .NotEmpty()
            .WithMessage("Position Id is required.");

        RuleFor(x => x.UpdatedById)
            .NotEmpty()
            .WithMessage("UpdatedById is required.");

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Position Name is required.")
            .Must(PositionValidator.IsNameValid)
            .WithMessage($"Position Name must be between {PositionValidator.NameMinLength} and {PositionValidator.NameMaxLength} characters.");
    }
}
