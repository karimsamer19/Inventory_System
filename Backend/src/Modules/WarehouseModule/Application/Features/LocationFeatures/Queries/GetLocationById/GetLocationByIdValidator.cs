using FluentValidation;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationById;

public class GetLocationByIdValidator : AbstractValidator<GetLocationByIdQuery>
{
    public GetLocationByIdValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Id is required.");
    }
}
