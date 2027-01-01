using FluentValidation;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.ActivateWarehouse;

public class ActivateWarehouseValidator : AbstractValidator<ActivateWarehouseCommand>
{
    public ActivateWarehouseValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
