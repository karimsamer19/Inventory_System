using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationParent;

public class ChangeLocationParentHandler(
    ILocationQueryRepository locationQueryRepository,
    ILocationTypeQueryRepository locationTypeQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<ChangeLocationParentCommand, Result<LocationResponse>>
{
    public async ValueTask<Result<LocationResponse>> Handle(
        ChangeLocationParentCommand request,
        CancellationToken cancellationToken)
    {
        Location? location = await locationQueryRepository.FindLocationById(request.Id, cancellationToken);
        if (location is null)
            return LocationErrors.LocationNotFound(request.Id);

        if (location.IsArchived())
            return LocationErrors.LocationArchived(location.Id);

        if (location.ParentLocationId == request.ParentLocationId)
            return Result.Success(LocationMapper.ToLocationResponse(location));

        if (request.ParentLocationId.HasValue)
        {
            Guid parentId = request.ParentLocationId.Value;

            if (parentId == location.Id)
                return LocationErrors.CannotSetSelfAsParent(location.Id);

            Location? newParent = await locationQueryRepository.FindLocationById(parentId, cancellationToken);
            if (newParent is null)
                return LocationErrors.ParentLocationNotFound(parentId);

            if (newParent.IsArchived())
                return LocationErrors.ParentLocationArchived(parentId);

            if (newParent.WarehouseId != location.WarehouseId)
                return LocationErrors.ParentLocationDifferentWarehouse(parentId, location.WarehouseId);

            bool createsCycle = await locationQueryRepository.IsDescendantAsync(
                location.Id,
                newParent.Id,
                cancellationToken);

            if (createsCycle)
                return LocationErrors.CannotSetDescendantAsParent(location.Id, newParent.Id);

            LocationType? parentLocationType = await locationTypeQueryRepository.FindById(
                newParent.LocationTypeId,
                cancellationToken);

            if (parentLocationType is null || !parentLocationType.AllowedChildren.Any(r => r.ChildTypeId == location.LocationTypeId))
                return LocationErrors.LocationTypeNotAllowedAsChild(newParent.LocationTypeId, location.LocationTypeId);
        }

        location.ChangeParent(request.ParentLocationId, request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success(LocationMapper.ToLocationResponse(location));
    }
}
