using FluentValidation;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseById;

public class GetWarehouseByIdValidator : AbstractValidator<GetWarehouseByIdQuery>
{
    public GetWarehouseByIdValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");
    }
}
