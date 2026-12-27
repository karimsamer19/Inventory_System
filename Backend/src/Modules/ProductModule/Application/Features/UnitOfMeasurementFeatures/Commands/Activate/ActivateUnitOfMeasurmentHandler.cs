using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.Activate;

public class ActivateUnitOfMeasurmentHandler(
    IUnitOfMeasurementRepository unitOfMeasurementRepository,
    ICommitChanges commitChanges
) :
    IRequestHandler<ActivateUnitOfMeasurmentCommand, Result>
{
    public async ValueTask<Result> Handle(ActivateUnitOfMeasurmentCommand request, CancellationToken cancellationToken)
    {
        // Find Unit
        UnitOfMeasurement? unitOfMeasurement = await unitOfMeasurementRepository.FindByIdAsync(request.UnitId, cancellationToken);
        if (unitOfMeasurement == null)
            return Result.NotFound("Unit of Measurement is not found");

        // Activate
        if (unitOfMeasurement.Status == UnitOfMeasurementStatus.Inactive)
        {
            unitOfMeasurement.Activate(request.UpdatedById);
            await commitChanges.SaveChangesAsync(cancellationToken);
        }
        return Result.Success();
    }
}
