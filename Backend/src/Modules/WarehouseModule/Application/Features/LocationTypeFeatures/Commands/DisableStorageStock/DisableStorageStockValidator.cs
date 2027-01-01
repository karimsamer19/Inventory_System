using FluentValidation;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DisableStorageStock;

public class DisableStorageStockValidator : AbstractValidator<DisableStorageStockCommand>
{
    public DisableStorageStockValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
