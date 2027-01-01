using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationChildren;

public class GetLocationChildrenHandler(ILocationQueryRepository locationQueryRepository)
    : IRequestHandler<GetLocationChildrenQuery, Result<ICollection<LocationResponse>>>
{
    public async ValueTask<Result<ICollection<LocationResponse>>> Handle(
        GetLocationChildrenQuery request,
        CancellationToken cancellationToken)
    {
        bool parentExists = await locationQueryRepository.AnyLocationById(request.ParentLocationId, cancellationToken);

        if (!parentExists)
            return LocationErrors.ParentLocationNotFound(request.ParentLocationId);

        ICollection<Location> children = await locationQueryRepository.GetChildrenByParentId(
            request.ParentLocationId,
            cancellationToken);

        return Result.Success(LocationMapper.ToLocationResponses(children));
    }
}
