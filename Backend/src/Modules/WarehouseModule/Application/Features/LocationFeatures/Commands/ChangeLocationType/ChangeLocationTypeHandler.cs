using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Contracts;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationType;

public class ChangeLocationTypeHandler(
    ILocationQueryRepository locationQueryRepository,
    ILocationTypeQueryRepository locationTypeQueryRepository,
    ILocationStockChecker locationStockChecker,
    ICommitChanges commitChanges)
    : IRequestHandler<ChangeLocationTypeCommand, Result<LocationResponse>>
{
    public async ValueTask<Result<LocationResponse>> Handle(
        ChangeLocationTypeCommand request,
        CancellationToken cancellationToken)
    {
        Location? location = await locationQueryRepository.FindLocationById(request.Id, cancellationToken);
        if (location is null)
            return LocationErrors.LocationNotFound(request.Id);

        if (location.IsArchived())
            return LocationErrors.LocationArchived(location.Id);

        if (location.LocationTypeId == request.LocationTypeId)
            return Result.Success(LocationMapper.ToLocationResponse(location));

        LocationType? newLocationType = await locationTypeQueryRepository.FindById(request.LocationTypeId, cancellationToken);
        if (newLocationType is null)
            return LocationErrors.LocationTypeNotFound(request.LocationTypeId);

        if (!newLocationType.IsActive())
            return LocationErrors.LocationTypeNotActive(request.LocationTypeId);

        if (!newLocationType.CanStoreStock && await locationStockChecker.AnyStockForLocationAsync(location.Id, cancellationToken))
            return LocationErrors.CannotChangeLocationTypeWithStock(location.Id);

        if (location.ParentLocationId.HasValue)
        {
            Location? parentLocation = await locationQueryRepository.FindLocationById(
                location.ParentLocationId.Value,
                cancellationToken);

            if (parentLocation is not null)
            {
                LocationType? parentLocationType = await locationTypeQueryRepository.FindById(
                    parentLocation.LocationTypeId,
                    cancellationToken);

                if (parentLocationType is null || !parentLocationType.AllowedChildren.Any(r => r.ChildTypeId == newLocationType.Id))
                    return LocationErrors.LocationTypeNotAllowedAsChild(parentLocation.LocationTypeId, newLocationType.Id);
            }
        }

        if (location.Children.Count > 0)
        {
            HashSet<Guid> allowedChildTypeIds = [.. newLocationType.AllowedChildren.Select(r => r.ChildTypeId)];
            if (location.Children.Any(c => !allowedChildTypeIds.Contains(c.LocationTypeId)))
                return LocationErrors.NewLocationTypeDoesNotAllowExistingChildren(location.Id, newLocationType.Id);
        }

        location.ChangeLocationType(request.LocationTypeId, request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success(LocationMapper.ToLocationResponse(location));
    }
}
