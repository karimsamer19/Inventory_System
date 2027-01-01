using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.RestoreLocation;

public class RestoreLocationHandler(
    ILocationQueryRepository locationQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<RestoreLocationCommand, Result>
{
    public async ValueTask<Result> Handle(
        RestoreLocationCommand request,
        CancellationToken cancellationToken)
    {
        Location? location = await locationQueryRepository.FindLocationById(request.Id, cancellationToken);
        if (location is null)
            return LocationErrors.LocationNotFound(request.Id);

        if (!location.IsArchived())
            return LocationErrors.LocationNotArchived(location.Id);

        if (location.ParentLocationId.HasValue)
        {
            Location? parentLocation = await locationQueryRepository.FindLocationById(
                location.ParentLocationId.Value,
                cancellationToken);

            if (parentLocation is null)
                return LocationErrors.ParentLocationNotFound(location.ParentLocationId.Value);

            if (parentLocation.IsArchived())
                return LocationErrors.ParentLocationArchived(parentLocation.Id);
        }

        location.Restore(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
