using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeByName;

public class GetLocationTypeByNameValidator : AbstractValidator<GetLocationTypeByNameQuery>
{
    public GetLocationTypeByNameValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Location Type Name is required.")
            .Must(LocationTypeValidator.IsNameValid)
            .WithMessage($"Location Type Name must be between {LocationTypeValidator.NameMinLength} and {LocationTypeValidator.NameMaxLength} characters.");
    }
}
