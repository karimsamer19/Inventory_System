using FluentValidation;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.ArchiveWarehouse;

public class ArchiveWarehouseValidator : AbstractValidator<ArchiveWarehouseCommand>
{
    public ArchiveWarehouseValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
