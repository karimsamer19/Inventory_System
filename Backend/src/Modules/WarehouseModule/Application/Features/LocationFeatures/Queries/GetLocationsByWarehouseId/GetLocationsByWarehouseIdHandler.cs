using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByWarehouseId;

public class GetLocationsByWarehouseIdHandler(
    ILocationQueryRepository locationQueryRepository,
    IWarehouseQueryRepository warehouseQueryRepository)
    : IRequestHandler<GetLocationsByWarehouseIdQuery, Result<ICollection<LocationResponse>>>
{
    public async ValueTask<Result<ICollection<LocationResponse>>> Handle(
        GetLocationsByWarehouseIdQuery request,
        CancellationToken cancellationToken)
    {
        bool warehouseExists = await warehouseQueryRepository.ExistsWarehouseById(request.WarehouseId, cancellationToken);

        if (!warehouseExists)
            return LocationErrors.WarehouseNotFound(request.WarehouseId);

        ICollection<Location> locations = await locationQueryRepository.GetLocationsByWarehouseId(
            request.WarehouseId,
            cancellationToken);

        return Result.Success(LocationMapper.ToLocationResponses(locations));
    }
}
