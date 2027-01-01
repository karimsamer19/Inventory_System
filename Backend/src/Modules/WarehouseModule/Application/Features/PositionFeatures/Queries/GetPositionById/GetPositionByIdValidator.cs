using FluentValidation;

namespace WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionById;

public class GetPositionByIdValidator : AbstractValidator<GetPositionByIdQuery>
{
    public GetPositionByIdValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Position Id is required.");
    }
}
