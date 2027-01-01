using FluentValidation;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeById;

public class GetLocationTypeByIdValidator : AbstractValidator<GetLocationTypeByIdQuery>
{
    public GetLocationTypeByIdValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");
    }
}
