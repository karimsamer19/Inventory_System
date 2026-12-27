using System;
using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.RemoveUnit;

public class RemoveUnitOfMeasurementHandler(
    ICommitChanges commitChanges,
    IUnitOfMeasurementCommandRepository unitOfMeasurementCommandRepository,
    IUnitOfMeasurementRepository unitOfMeasurementRepository
) : IRequestHandler<RemoveUnitOfMeasurementCommand, Result>
{
    public async ValueTask<Result> Handle(RemoveUnitOfMeasurementCommand request, CancellationToken cancellationToken)
    {
        // Find Unit
        UnitOfMeasurement? unitOfMeasurement = await unitOfMeasurementRepository.FindByIdAsync(request.UnitId, cancellationToken);

        if (unitOfMeasurement == null)
            return Result.NotFound("Unit of Measurement is not found");

        if (unitOfMeasurement.Status == UnitOfMeasurementStatus.Active)
            return Result.Conflict("Unit of Measurement is active", "cannot remove Unit of measurement when it active");

        // Remove
        unitOfMeasurementCommandRepository.Remove(unitOfMeasurement);
        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.SuccessWithMessage($"Unit with id: {request.UnitId} has been removed");
    }
}
