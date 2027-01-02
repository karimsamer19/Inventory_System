using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ActivateLocation;

public class ActivateLocationHandler(
    ILocationQueryRepository locationQueryRepository,
    IWarehouseQueryRepository warehouseQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<ActivateLocationCommand, Result>
{
    public async ValueTask<Result> Handle(
        ActivateLocationCommand request,
        CancellationToken cancellationToken)
    {
        Location? location = await locationQueryRepository.FindLocationById(request.Id, cancellationToken);
        if (location is null)
            return LocationErrors.LocationNotFound(request.Id);

        if (location.IsActive())
            return LocationErrors.LocationIsAlreadyActive(location.Id);

        if (location.IsArchived())
            return LocationErrors.LocationArchived(location.Id);

        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(
            location.WarehouseId,
            cancellationToken);
        if (warehouse is null)
            return LocationErrors.WarehouseNotFound(location.WarehouseId);

        if (!warehouse.IsActive())
            return LocationErrors.WarehouseNotActive(warehouse.Id);

        if (location.ParentLocationId.HasValue)
        {
            Location? parentLocation = await locationQueryRepository.FindLocationById(
                location.ParentLocationId.Value,
                cancellationToken);

            if (parentLocation is null)
                return LocationErrors.ParentLocationNotFound(location.ParentLocationId.Value);

            if (!parentLocation.IsActive())
                return LocationErrors.ParentLocationNotActive(parentLocation.Id);
        }

        location.Activate(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
