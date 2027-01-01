using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByPositionId;

public class GetEmployeesByPositionIdValidator : AbstractValidator<GetEmployeesByPositionIdQuery>
{
    public GetEmployeesByPositionIdValidator()
    {
        RuleFor(x => x.PositionId)
            .NotEmpty()
            .WithMessage("Position Id is required.");
    }
}
