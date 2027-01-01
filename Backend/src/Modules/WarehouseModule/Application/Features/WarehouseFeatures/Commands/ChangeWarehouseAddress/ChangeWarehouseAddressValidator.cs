using FluentValidation;
using WarehouseModule.Application.Features.WarehouseFeatures.Validators;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.ChangeWarehouseAddress;

public class ChangeWarehouseAddressValidator : AbstractValidator<ChangeWarehouseAddressCommand>
{
    public ChangeWarehouseAddressValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");

        RuleFor(x => x.Address)
            .NotNull()
            .WithMessage("Warehouse Address is required.")
            .SetValidator(new AddressDtoValidator());
    }
}
