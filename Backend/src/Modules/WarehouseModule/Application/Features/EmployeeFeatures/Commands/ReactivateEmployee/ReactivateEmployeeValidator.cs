using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.ReactivateEmployee;

public class ReactivateEmployeeValidator : AbstractValidator<ReactivateEmployeeCommand>
{
    public ReactivateEmployeeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Employee Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
