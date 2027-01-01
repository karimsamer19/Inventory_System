using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.ExtendEmployeeAssignment;

public class ExtendEmployeeAssignmentValidator : AbstractValidator<ExtendEmployeeAssignmentCommand>
{
    public ExtendEmployeeAssignmentValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Employee Id is required.");

        RuleFor(x => x.NewEndAt)
            .Must(newEndAt => newEndAt > DateTime.UtcNow)
            .WithMessage("NewEndAt must be in the future.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
