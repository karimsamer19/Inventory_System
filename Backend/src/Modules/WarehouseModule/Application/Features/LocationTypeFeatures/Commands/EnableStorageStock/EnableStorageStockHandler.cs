using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.EnableStorageStock;

public class EnableStorageStockHandler(
    ICommitChanges commitChanges,
    ILocationTypeQueryRepository locationTypeQueryRepository
) : IRequestHandler<EnableStorageStockCommand, Result<LocationTypeResponse>>
{
    public async ValueTask<Result<LocationTypeResponse>> Handle(EnableStorageStockCommand request, CancellationToken cancellationToken)
    {
        LocationType? locationType = await locationTypeQueryRepository.FindLocationTypeById(request.Id, cancellationToken);

        if (locationType == null)
            return LocationTypeErrors.LocationTypeNotFound(request.Id);

        if (locationType.IsArchived())
            return LocationTypeErrors.LocationTypeArchived(locationType.Id);

        if (locationType.CanStoreStock)
            return LocationTypeMapper.ToLocationTypeResponse(locationType);

        locationType.EnableStockStorage(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return LocationTypeMapper.ToLocationTypeResponse(locationType);
    }
}
