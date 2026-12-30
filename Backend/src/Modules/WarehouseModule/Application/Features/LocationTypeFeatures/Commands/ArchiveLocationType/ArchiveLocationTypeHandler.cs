using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ArchiveLocationType;

public class ArchiveLocationTypeHandler(
    ILocationTypeQueryRepository locationTypeRepository,
    ICommitChanges commitChanges
) : IRequestHandler<ArchiveLocationTypeCommand, Result>
{
    public async ValueTask<Result> Handle(ArchiveLocationTypeCommand request, CancellationToken cancellationToken)
    {
        LocationType? locationType = await locationTypeRepository.FindById(request.LocationTypeId, cancellationToken);

        if (locationType is null)
            return LocationTypeErrors.LocationTypeNotFound(request.LocationTypeId);

        if (locationType.IsArchived())
            return Result.Success();

        if (locationType.IsActive())
            return LocationTypeErrors.LocationIsActive(request.LocationTypeId);
        
        locationType.Archive(request.ArchivedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
