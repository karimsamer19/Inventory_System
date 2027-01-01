using FluentValidation;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.AssignEmployee;

public class AssignEmployeeValidator : AbstractValidator<AssignEmployeeCommand>
{
    public AssignEmployeeValidator()
    {
        RuleFor(x => x.AssignedById)
            .NotEmpty()
            .WithMessage("AssignedById is required.");

        RuleFor(x => x.DTO)
            .NotNull()
            .WithMessage("Employee assignment data is required.");

        When(x => x.DTO is not null, () =>
        {
            RuleFor(x => x.DTO.UserId)
                .NotEmpty()
                .WithMessage("User Id is required.");

            RuleFor(x => x.DTO.WarehouseId)
                .NotEmpty()
                .WithMessage("Warehouse Id is required.");

            RuleFor(x => x.DTO.WarehousePositionId)
                .NotEmpty()
                .WithMessage("Warehouse Position Id is required.");

            RuleFor(x => x.DTO.EndAt)
                .Must(endAt => !endAt.HasValue || endAt.Value > DateTime.UtcNow)
                .WithMessage("EndAt must be in the future.");
        });
    }
}
