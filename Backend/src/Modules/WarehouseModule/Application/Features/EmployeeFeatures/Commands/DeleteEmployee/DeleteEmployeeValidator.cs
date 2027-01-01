using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.DeleteEmployee;

public class DeleteEmployeeValidator : AbstractValidator<DeleteEmployeeCommand>
{
    public DeleteEmployeeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Employee Id is required.");
    }
}
