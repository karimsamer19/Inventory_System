using FluentValidation;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.EnableStorageStock;

public class EnableStorageStockValidator : AbstractValidator<EnableStorageStockCommand>
{
    public EnableStorageStockValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
