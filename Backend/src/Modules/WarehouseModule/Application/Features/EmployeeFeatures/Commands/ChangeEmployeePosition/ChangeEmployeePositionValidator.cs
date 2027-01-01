using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.ChangeEmployeePosition;

public class ChangeEmployeePositionValidator : AbstractValidator<ChangeEmployeePositionCommand>
{
    public ChangeEmployeePositionValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Employee Id is required.");

        RuleFor(x => x.NewWarehousePositionId)
            .NotEmpty()
            .WithMessage("New Warehouse Position Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
