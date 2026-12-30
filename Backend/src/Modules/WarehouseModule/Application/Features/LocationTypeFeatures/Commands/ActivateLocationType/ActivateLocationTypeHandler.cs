using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ActivateLocationType;

public class ActivateLocationTypeHandler(
    ILocationTypeQueryRepository locationTypeRepository,
    ICommitChanges commitChanges
) : IRequestHandler<ActivateLocationTypeCommand, Result>
{
    public async ValueTask<Result> Handle(ActivateLocationTypeCommand request, CancellationToken cancellationToken)
    {
        var locationType = await locationTypeRepository.FindById(request.LocationTypeId, cancellationToken);

        if (locationType is null)
            return LocationTypeErrors.LocationTypeNotFound(request.LocationTypeId);

        if (locationType.IsActive())
            return Result.Success();
        
        if(locationType.IsArchived())
            return LocationTypeErrors.LocationTypeArchived(request.LocationTypeId);
        
        locationType.Activate(request.ActivatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
