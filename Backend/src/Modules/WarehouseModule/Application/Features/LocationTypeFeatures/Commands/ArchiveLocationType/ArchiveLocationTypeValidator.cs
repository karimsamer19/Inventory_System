using FluentValidation;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ArchiveLocationType;

public class ArchiveLocationTypeValidator : AbstractValidator<ArchiveLocationTypeCommand>
{
    public ArchiveLocationTypeValidator()
    {
        RuleFor(x => x.LocationTypeId)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");

        RuleFor(x => x.ArchivedBy)
            .NotEmpty()
            .WithMessage("ArchivedBy is required.");
    }
}
