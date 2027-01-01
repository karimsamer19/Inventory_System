using FluentValidation;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByTypeId;

public class GetLocationsByTypeIdValidator : AbstractValidator<GetLocationsByTypeIdQuery>
{
    public GetLocationsByTypeIdValidator()
    {
        RuleFor(x => x.LocationTypeId)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");
    }
}
