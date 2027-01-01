using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.EndEmployeeAssignment;

public class EndEmployeeAssignmentValidator : AbstractValidator<EndEmployeeAssignmentCommand>
{
    public EndEmployeeAssignmentValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Employee Id is required.");

        RuleFor(x => x.EndedById)
            .NotEmpty()
            .WithMessage("EndedById is required.");
    }
}
