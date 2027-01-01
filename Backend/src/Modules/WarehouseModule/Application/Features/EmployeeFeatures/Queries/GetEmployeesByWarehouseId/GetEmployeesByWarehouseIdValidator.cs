using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByWarehouseId;

public class GetEmployeesByWarehouseIdValidator : AbstractValidator<GetEmployeesByWarehouseIdQuery>
{
    public GetEmployeesByWarehouseIdValidator()
    {
        RuleFor(x => x.WarehouseId)
            .NotEmpty()
            .WithMessage("Warehouse Id is required.");
    }
}
