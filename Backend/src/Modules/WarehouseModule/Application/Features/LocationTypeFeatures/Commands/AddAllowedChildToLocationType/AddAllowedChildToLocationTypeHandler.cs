using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.AddAllowedChildToLocationType;

public class AddAllowedChildToLocationTypeHandler(
    ILocationTypeQueryRepository locationTypeRepository,
    ICommitChanges commitChanges
) : IRequestHandler<AddAllowedChildToLocationTypeCommand, Result>
{
    public async ValueTask<Result> Handle(AddAllowedChildToLocationTypeCommand request, CancellationToken cancellationToken)
    {
        // Find Location Type by Id
        LocationType? locationType = await locationTypeRepository.FindById(request.LocationTypeId, cancellationToken);
        if (locationType == null)
            return LocationTypeErrors.LocationTypeNotFound(request.LocationTypeId);

        // Check if the Location Type is archived
        if (locationType.IsArchived())
            return LocationTypeErrors.LocationTypeArchived(request.LocationTypeId);

        // Find Allowed Child Location Type by Id
        LocationType? allowedChildLocationType = await locationTypeRepository.FindById(request.AllowedChildLocationTypeId, cancellationToken);

        if (allowedChildLocationType == null)
            return LocationTypeErrors.LocationTypeNotFound(request.AllowedChildLocationTypeId);

        // A Location Type cannot contain itself
        if (allowedChildLocationType.Id == locationType.Id)
            return LocationTypeErrors.CannotAddSelfAsAllowedChild(locationType.Id);

        // Check if the Allowed Child Location Type is archived
        if (allowedChildLocationType.IsArchived())
            return LocationTypeErrors.LocationTypeArchived(request.AllowedChildLocationTypeId);

        // Check if the Allowed Child Location Type is already an allowed child
        if (locationType.AllowedChildren.Any(ac => ac.ChildTypeId == allowedChildLocationType.Id))
            return LocationTypeErrors.AllowedChildAlreadyExists(allowedChildLocationType.Id);

        // Check for cycles: is the parent already under the child?
        bool createsCycle = await locationTypeRepository.IsDescendantAsync(
            allowedChildLocationType.Id,  // نبدأ من الـ child
            locationType.Id,              // وندور على الـ parent
            cancellationToken
        );

        if (createsCycle)
            return LocationTypeErrors.CannotAddDescendantAsAllowedChild(locationType.Id, allowedChildLocationType.Id);

        // Add Allowed Child Location Type to the Location Type
        locationType.AddAllowedChild(allowedChildLocationType.Id, request.UpdatedBy);

        // Save changes to the database & Return The Result
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}