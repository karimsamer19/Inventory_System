using FluentValidation;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.RestoreLocation;

public class RestoreLocationValidator : AbstractValidator<RestoreLocationCommand>
{
    public RestoreLocationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
