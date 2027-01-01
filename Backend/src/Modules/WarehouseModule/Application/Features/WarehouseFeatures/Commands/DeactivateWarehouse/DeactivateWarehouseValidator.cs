using FluentValidation;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeactivateWarehouse;

public class DeactivateWarehouseValidator : AbstractValidator<DeactivateWarehouseCommand>
{
    public DeactivateWarehouseValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
