using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeById;

public class GetEmployeeByIdValidator : AbstractValidator<GetEmployeeByIdQuery>
{
    public GetEmployeeByIdValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Employee Id is required.");
    }
}
