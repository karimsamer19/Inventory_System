using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeByUserId;

public class GetEmployeeByUserIdValidator : AbstractValidator<GetEmployeeByUserIdQuery>
{
    public GetEmployeeByUserIdValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required.");
    }
}
