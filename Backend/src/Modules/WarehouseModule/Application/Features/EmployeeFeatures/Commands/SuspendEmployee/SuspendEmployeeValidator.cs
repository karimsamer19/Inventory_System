using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.SuspendEmployee;

public class SuspendEmployeeValidator : AbstractValidator<SuspendEmployeeCommand>
{
    public SuspendEmployeeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Employee Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
