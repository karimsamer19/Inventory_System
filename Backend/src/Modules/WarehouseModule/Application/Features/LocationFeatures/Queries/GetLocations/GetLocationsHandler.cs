using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocations;

public class GetLocationsHandler(ILocationQueryRepository locationQueryRepository)
    : IRequestHandler<GetLocationsQuery, Result<ICollection<LocationResponse>>>
{
    public async ValueTask<Result<ICollection<LocationResponse>>> Handle(
        GetLocationsQuery request,
        CancellationToken cancellationToken)
    {
        ICollection<Location> locations = await locationQueryRepository.Locations(cancellationToken);

        return Result.Success(LocationMapper.ToLocationResponses(locations));
    }
}
