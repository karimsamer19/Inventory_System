using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByCode;

public class GetWarehouseByCodeValidator : AbstractValidator<GetWarehouseByCodeQuery>
{
    public GetWarehouseByCodeValidator()
    {
        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Warehouse Code is required.")
            .Must(WarehouseValidator.IsCodeValid)
            .WithMessage($"Warehouse Code must be between {WarehouseValidator.CodeMinLength} and {WarehouseValidator.CodeMaxLength} characters.");
    }
}
