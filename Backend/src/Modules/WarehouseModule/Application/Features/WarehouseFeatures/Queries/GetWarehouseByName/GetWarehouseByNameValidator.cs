using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByName;

public class GetWarehouseByNameValidator : AbstractValidator<GetWarehouseByNameQuery>
{
    public GetWarehouseByNameValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Warehouse Name is required.")
            .Must(WarehouseValidator.IsNameValid)
            .WithMessage($"Warehouse Name must be between {WarehouseValidator.NameMinLength} and {WarehouseValidator.NameMaxLength} characters.");
    }
}
