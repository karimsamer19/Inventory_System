using FluentValidation;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByWarehouseId;

public class GetLocationsByWarehouseIdValidator : AbstractValidator<GetLocationsByWarehouseIdQuery>
{
    public GetLocationsByWarehouseIdValidator()
    {
        RuleFor(x => x.WarehouseId)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");
    }
}
