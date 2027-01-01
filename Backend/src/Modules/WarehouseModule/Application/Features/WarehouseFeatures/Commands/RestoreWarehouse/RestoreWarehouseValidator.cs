using FluentValidation;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.RestoreWarehouse;

public class RestoreWarehouseValidator : AbstractValidator<RestoreWarehouseCommand>
{
    public RestoreWarehouseValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
