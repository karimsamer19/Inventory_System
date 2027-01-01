using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.UpdateWarehouse;

public class UpdateWarehouseValidator : AbstractValidator<UpdateWarehouseCommand>
{
    public UpdateWarehouseValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");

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
        });
    }
}
