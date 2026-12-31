using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.RemoveAllowedChildToLocationType;

public class RemoveAllowedChildToLocationTypeHandler(
    ILocationTypeQueryRepository locationTypeRepository,
    ICommitChanges commitChanges,
    ILocationQueryRepository locationQueryRepository
) : IRequestHandler<RemoveAllowedChildToLocationTypeCommand, Result>
{
    public async ValueTask<Result> Handle(RemoveAllowedChildToLocationTypeCommand request, CancellationToken cancellationToken)
    {
        // Find Location Type by Id
        LocationType? locationType = await locationTypeRepository.FindById(request.LocationTypeId, cancellationToken);
        if (locationType is null)
            return LocationTypeErrors.LocationTypeNotFound(request.LocationTypeId);

        // Archived types cannot be modified
        if (locationType.IsArchived())
            return LocationTypeErrors.LocationTypeArchived(locationType.Id);

        // The child must already be an allowed child
        if (!locationType.AllowedChildren.Any(ac => ac.ChildTypeId == request.AllowedChildLocationTypeId))
            return LocationTypeErrors.LocationTypeNotFound(request.AllowedChildLocationTypeId);

        // Existing locations still depend on this rule
        bool isInUse = await locationQueryRepository.AnyChildOfTypeAsync(
            locationType.Id, request.AllowedChildLocationTypeId, cancellationToken);
        
        if (isInUse)
            return LocationTypeErrors.AllowedChildNotFound(request.AllowedChildLocationTypeId);

        locationType.RemoveAllowedChild(request.AllowedChildLocationTypeId, request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
