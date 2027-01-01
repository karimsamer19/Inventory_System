using FluentValidation;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ArchiveLocation;

public class ArchiveLocationValidator : AbstractValidator<ArchiveLocationCommand>
{
    public ArchiveLocationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Id is required.");

        RuleFor(x => x.UpdatedBy)
            .NotEmpty()
            .WithMessage("UpdatedBy is required.");
    }
}
