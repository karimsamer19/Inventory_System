using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.Deactivate;

public class DeactivateUnitOfMeasurementHandler(
    ICommitChanges commitChanges, IUnitOfMeasurementRepository unitOfMeasurementRepository
) : IRequestHandler<DeactivateUnitOfMeasurementCommand, Result>
{
    public async ValueTask<Result> Handle(DeactivateUnitOfMeasurementCommand request, CancellationToken cancellationToken)
    {
        // Find Unit
        UnitOfMeasurement? unitOfMeasurement = await unitOfMeasurementRepository.FindByIdAsync(request.UnitId, cancellationToken);

        if (unitOfMeasurement == null)
            return Result.NotFound("Unit of Measurement is not found");

        // Deactivate
        if (unitOfMeasurement.Status == UnitOfMeasurementStatus.Active)
        {
            unitOfMeasurement.Deactivate(request.UpdatedById);
            await commitChanges.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
