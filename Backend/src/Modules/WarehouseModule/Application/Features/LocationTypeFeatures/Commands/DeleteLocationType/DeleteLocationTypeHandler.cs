using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeleteLocationType;

public class DeleteLocationTypeHandler(
    ICommitChanges commitChanges,
    ILocationTypeQueryRepository locationTypeQueryRepository,
    ILocationTypeCommandRepository locationTypeCommandRepository,
    ILocationQueryRepository locationQueryRepository
) : IRequestHandler<DeleteLocationTypeCommand, Result>
{
    public async ValueTask<Result> Handle(DeleteLocationTypeCommand request, CancellationToken cancellationToken)
    {
        // Find Location Type
        LocationType? locationType = await locationTypeQueryRepository.FindLocationTypeById(request.Id, cancellationToken);

        if (locationType == null)
            return LocationTypeErrors.LocationTypeNotFound(request.Id);
        
        // Check Status
        if (locationType.IsActive())
            return LocationTypeErrors.CannotDeleteActiveLocationType(locationType.Id);

        if (locationType.IsInactive())
            return LocationTypeErrors.CannotDeleteInactiveLocationType(locationType.Id);
        
        // Check location type has child
        if (locationType.AllowedChildren.Count > 0)
            return LocationTypeErrors.CannotDeleteLocationTypeHasChildren(locationType.Id);

        
        // Check is Location Type used in Location Entity
        bool existsLocation = await locationQueryRepository.AnyWithTypeIdAsync(locationType.Id, cancellationToken);

        if (existsLocation)
            return LocationTypeErrors.CannotDeleteLocationTypeInUse(request.Id);

        // Is location type used As a child 
        bool isUsedAsChild = await locationTypeQueryRepository.IsUsedAsChildAsync(locationType.Id, cancellationToken);

        if (isUsedAsChild)
            return LocationTypeErrors.CannotDeleteLocationTypeUsedAsChild(locationType.Id);


        // Remove
        locationTypeCommandRepository.Remove(locationType);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Return result
        return Result.Success();
    }
}
