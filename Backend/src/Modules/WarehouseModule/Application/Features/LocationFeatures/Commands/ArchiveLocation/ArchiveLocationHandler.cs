using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Contracts;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ArchiveLocation;

public class ArchiveLocationHandler(
    ILocationQueryRepository locationQueryRepository,
    ILocationStockChecker locationStockChecker,
    ICommitChanges commitChanges)
    : IRequestHandler<ArchiveLocationCommand, Result>
{
    public async ValueTask<Result> Handle(
        ArchiveLocationCommand request,
        CancellationToken cancellationToken)
    {
        Location? location = await locationQueryRepository.FindLocationById(request.Id, cancellationToken);
        if (location is null)
            return LocationErrors.LocationNotFound(request.Id);

        if (location.IsArchived())
            return LocationErrors.LocationArchived(location.Id);

        if (location.IsActive())
            return LocationErrors.CannotArchiveActiveLocation(location.Id);

        if (location.Children.Any(c => !c.IsArchived()))
            return LocationErrors.CannotArchiveLocationWithNonArchivedChildren(location.Id);

        if (await locationStockChecker.AnyStockForLocationAsync(location.Id, cancellationToken))
            return LocationErrors.CannotArchiveLocationWithStock(location.Id);

        location.Archive(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
