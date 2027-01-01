using FluentValidation;
using WarehouseModule.Application.Features.WarehouseFeatures.Validators;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.CreateWarehouse;

public class CreateWarehouseValidator : AbstractValidator<CreateWarehouseCommand>
{
    public CreateWarehouseValidator()
    {
        RuleFor(x => x.CreatedBy)
            .NotEmpty()
            .WithMessage("CreatedBy is required.");

        RuleFor(x => x.DTO)
            .NotNull()
            .WithMessage("Warehouse data is required.");

        When(x => x.DTO is not null, () =>
        {
            RuleFor(x => x.DTO.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Warehouse Name is required.")
                .Must(WarehouseValidator.IsNameValid)
                .WithMessage($"Warehouse Name must be between {WarehouseValidator.NameMinLength} and {WarehouseValidator.NameMaxLength} characters.");

            RuleFor(x => x.DTO.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Warehouse Code is required.")
                .Must(WarehouseValidator.IsCodeValid)
                .WithMessage($"Warehouse Code must be between {WarehouseValidator.CodeMinLength} and {WarehouseValidator.CodeMaxLength} characters.");

            RuleFor(x => x.DTO.Address)
                .NotNull()
                .WithMessage("Warehouse Address is required.")
                .SetValidator(new AddressDtoValidator());
        });
    }
}
