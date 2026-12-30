using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypes;

public class GetLocationTypesHandler(
    ILocationTypeQueryRepository locationTypeQueryRepository) :
    IRequestHandler<GetLocationTypesQuery, Result<ICollection<LocationTypeResponse>>>
{
    public async ValueTask<Result<ICollection<LocationTypeResponse>>> Handle(GetLocationTypesQuery request, CancellationToken cancellationToken)
    {
        // Get Location Types
        ICollection<LocationType> locationType = await locationTypeQueryRepository.LocationTypes(cancellationToken);

        // Return List of DTOs
        return Result.Success(LocationTypeMapper.ToLocationTypes(locationType));
    }
}
