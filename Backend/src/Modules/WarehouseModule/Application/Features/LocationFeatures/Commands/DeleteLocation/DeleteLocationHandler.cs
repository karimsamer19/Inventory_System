using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Contracts;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.DeleteLocation;

public class DeleteLocationHandler(
    ILocationCommandRepository locationCommandRepository,
    ILocationQueryRepository locationQueryRepository,
    ILocationStockChecker locationStockChecker,
    ICommitChanges commitChanges)
    : IRequestHandler<DeleteLocationCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeleteLocationCommand request,
        CancellationToken cancellationToken)
    {
        Location? location = await locationQueryRepository.FindLocationById(request.Id, cancellationToken);
        if (location is null)
            return LocationErrors.LocationNotFound(request.Id);

        if (location.IsActive())
            return LocationErrors.CannotDeleteActiveLocation(location.Id);

        if (location.IsInactive())
            return LocationErrors.CannotDeleteInactiveLocation(location.Id);

        if (location.Children.Count > 0)
            return LocationErrors.CannotDeleteLocationWithChildren(location.Id);

        if (await locationStockChecker.AnyStockForLocationAsync(location.Id, cancellationToken))
            return LocationErrors.CannotDeleteLocationWithStock(location.Id);

        locationCommandRepository.Remove(location);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
