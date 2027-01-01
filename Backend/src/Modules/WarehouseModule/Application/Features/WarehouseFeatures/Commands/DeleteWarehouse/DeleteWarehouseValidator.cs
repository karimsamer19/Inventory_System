using FluentValidation;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeleteWarehouse;

public class DeleteWarehouseValidator : AbstractValidator<DeleteWarehouseCommand>
{
    public DeleteWarehouseValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");
    }
}
