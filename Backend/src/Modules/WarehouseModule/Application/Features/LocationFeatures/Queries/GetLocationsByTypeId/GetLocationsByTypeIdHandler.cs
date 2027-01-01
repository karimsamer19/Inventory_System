using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByTypeId;

public class GetLocationsByTypeIdHandler(
    ILocationQueryRepository locationQueryRepository,
    ILocationTypeQueryRepository locationTypeQueryRepository)
    : IRequestHandler<GetLocationsByTypeIdQuery, Result<ICollection<LocationResponse>>>
{
    public async ValueTask<Result<ICollection<LocationResponse>>> Handle(
        GetLocationsByTypeIdQuery request,
        CancellationToken cancellationToken)
    {
        bool locationTypeExists = await locationTypeQueryRepository.AnyById(request.LocationTypeId, cancellationToken);

        if (!locationTypeExists)
            return LocationErrors.LocationTypeNotFound(request.LocationTypeId);

        ICollection<Location> locations = await locationQueryRepository.GetLocationsByTypeId(
            request.LocationTypeId,
            cancellationToken);

        return Result.Success(LocationMapper.ToLocationResponses(locations));
    }
}
