using FluentValidation;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationChildren;

public class GetLocationChildrenValidator : AbstractValidator<GetLocationChildrenQuery>
{
    public GetLocationChildrenValidator()
    {
        RuleFor(x => x.ParentLocationId)
            .NotEmpty()
            .WithMessage("Parent Location Id is required.");
    }
}
