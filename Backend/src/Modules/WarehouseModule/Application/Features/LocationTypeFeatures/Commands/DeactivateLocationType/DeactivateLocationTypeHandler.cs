using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeactivateLocationType;

public class DeactivateLocationTypeHandler(
    ILocationTypeQueryRepository locationTypeRepository,
    ICommitChanges commitChanges
) : IRequestHandler<DeactivateLocationTypeCommand, Result>
{
    public async ValueTask<Result> Handle(DeactivateLocationTypeCommand request, CancellationToken cancellationToken)
    {
        var locationType = await locationTypeRepository.FindById(request.LocationTypeId, cancellationToken);

        if (locationType is null)
            return LocationTypeErrors.LocationTypeNotFound(request.LocationTypeId);

        if (locationType.IsInactive())
            return LocationTypeErrors.LocationTypeIsAlreadyInactive(request.LocationTypeId);
        if (locationType.IsArchived())
            return LocationTypeErrors.LocationTypeArchived(request.LocationTypeId);
        if (locationType.IsDraft())
            return LocationTypeErrors.LocationTypeIsDraft(request.LocationTypeId);

        locationType.Deactivate(request.DeactivatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

}
