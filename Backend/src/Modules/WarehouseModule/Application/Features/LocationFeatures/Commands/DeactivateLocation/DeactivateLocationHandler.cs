using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.DeactivateLocation;

public class DeactivateLocationHandler(
    ILocationQueryRepository locationQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<DeactivateLocationCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeactivateLocationCommand request,
        CancellationToken cancellationToken)
    {
        Location? location = await locationQueryRepository.FindLocationById(request.Id, cancellationToken);
        if (location is null)
            return LocationErrors.LocationNotFound(request.Id);

        if (location.IsArchived())
            return LocationErrors.LocationArchived(location.Id);

        if (!location.IsActive())
            return LocationErrors.LocationNotActive(location.Id);

        if (location.Children.Any(c => c.IsActive()))
            return LocationErrors.CannotDeactivateLocationWithActiveChildren(location.Id);

        location.Deactivate(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
