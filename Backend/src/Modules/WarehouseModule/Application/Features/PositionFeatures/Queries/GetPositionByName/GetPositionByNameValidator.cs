using FluentValidation;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionByName;

public class GetPositionByNameValidator : AbstractValidator<GetPositionByNameQuery>
{
    public GetPositionByNameValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Position Name is required.")
            .Must(PositionValidator.IsNameValid)
            .WithMessage($"Position Name must be between {PositionValidator.NameMinLength} and {PositionValidator.NameMaxLength} characters.");
    }
}
