using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.CreateLocation;

public class CreateLocationHandler(
    ILocationCommandRepository locationCommandRepository,
    ILocationQueryRepository locationQueryRepository,
    IWarehouseQueryRepository warehouseQueryRepository,
    ILocationTypeQueryRepository locationTypeQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<CreateLocationCommand, Result<LocationResponse>>
{
    public async ValueTask<Result<LocationResponse>> Handle(
        CreateLocationCommand request,
        CancellationToken cancellationToken)
    {
        CreateLocationRequest dto = request.DTO;
        string normalizedName = dto.Name.Trim();
        string normalizedCode = dto.Code.Trim().ToUpperInvariant();

        if (await locationQueryRepository.AnyLocationByName(normalizedName, cancellationToken))
            return LocationErrors.LocationNameAlreadyExists(normalizedName);

        if (await locationQueryRepository.AnyLocationByCode(normalizedCode, cancellationToken))
            return LocationErrors.LocationCodeAlreadyExists(normalizedCode);

        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(dto.WarehouseId, cancellationToken);
        if (warehouse is null)
            return LocationErrors.WarehouseNotFound(dto.WarehouseId);

        if (warehouse.IsArchived())
            return LocationErrors.WarehouseArchived(dto.WarehouseId);

        LocationType? locationType = await locationTypeQueryRepository.FindById(dto.LocationTypeId, cancellationToken);
        if (locationType is null)
            return LocationErrors.LocationTypeNotFound(dto.LocationTypeId);

        if (!locationType.IsActive())
            return LocationErrors.LocationTypeNotActive(dto.LocationTypeId);

        if (dto.ParentLocationId.HasValue)
        {
            Guid parentId = dto.ParentLocationId.Value;
            Location? parentLocation = await locationQueryRepository.FindLocationById(parentId, cancellationToken);
            if (parentLocation is null)
                return LocationErrors.ParentLocationNotFound(parentId);

            if (parentLocation.IsArchived())
                return LocationErrors.ParentLocationArchived(parentId);

            if (parentLocation.WarehouseId != dto.WarehouseId)
                return LocationErrors.ParentLocationDifferentWarehouse(parentId, dto.WarehouseId);

            LocationType? parentLocationType = await locationTypeQueryRepository.FindById(
                parentLocation.LocationTypeId,
                cancellationToken);

            if (parentLocationType is null || !parentLocationType.AllowedChildren.Any(r => r.ChildTypeId == dto.LocationTypeId))
                return LocationErrors.LocationTypeNotAllowedAsChild(parentLocation.LocationTypeId, dto.LocationTypeId);
        }

        Location location = LocationMapper.ToLocation(dto, request.CreatedBy);

        await locationCommandRepository.AddAsync(location, cancellationToken);
        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Created(LocationMapper.ToLocationResponse(location));
    }
}
