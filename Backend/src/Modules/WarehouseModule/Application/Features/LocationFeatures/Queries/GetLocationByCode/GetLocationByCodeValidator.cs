using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByCode;

public class GetLocationByCodeValidator : AbstractValidator<GetLocationByCodeQuery>
{
    public GetLocationByCodeValidator()
    {
        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Location Code is required.")
            .Must(LocationValidator.IsCodeValid)
            .WithMessage($"Location Code must be between {LocationValidator.CodeMinLength} and {LocationValidator.CodeMaxLength} characters.");
    }
}
