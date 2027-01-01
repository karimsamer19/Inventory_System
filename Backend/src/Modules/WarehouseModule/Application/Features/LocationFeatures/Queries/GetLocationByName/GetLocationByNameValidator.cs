using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByName;

public class GetLocationByNameValidator : AbstractValidator<GetLocationByNameQuery>
{
    public GetLocationByNameValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Location Name is required.")
            .Must(LocationValidator.IsNameValid)
            .WithMessage($"Location Name must be between {LocationValidator.NameMinLength} and {LocationValidator.NameMaxLength} characters.");
    }
}
