using FluentValidation;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeleteLocationType;

public class DeleteLocationTypeValidator : AbstractValidator<DeleteLocationTypeCommand>
{
    public DeleteLocationTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Location Type Id is required.");
    }
}
