using System;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Common.Mappings;

public static class LocationTypeMapper
{
    public static LocationType ToLocationType(CreateLocationTypeRequest request, string CreatedBy)
    {
        return new(request.Name, request.CanStoreStock, CreatedBy);
    }
    public static LocationType ToLocationType(UpdateLocationTypeRequest request, string UpdatedBy)
    {
        return new(request.Name, request.CanStoreStock, UpdatedBy);
    }
    public static LocationTypeResponse ToLocationTypeResponse(LocationType locationType)
    {
        return new(
            locationType.Id,
            locationType.Name,
            locationType.Status.ToString(),
            locationType.CanStoreStock
        );
    }
    public static ICollection<LocationTypeResponse> ToLocationTypes(ICollection<LocationType> locationType)
    {
        return [.. locationType.Select(ToLocationTypeResponse)];
    }
    public static LocationTypeDetailsResponse ToLocationDetailsType(LocationType locationType)
    {
        return new(
            locationType.Id,
            locationType.Name,
            locationType.Status.ToString(),
            locationType.CanStoreStock,
            locationType.CreatedAt,
            locationType.CreatedById,
            locationType.UpdatedAt,
            locationType.UpdatedById,
            [.. locationType.AllowedChildren.Select(ltr => ltr.ChildTypeId)]
        );
    }
    public static ICollection<LocationTypeDetailsResponse> ToLocationDetailsTypes(ICollection<LocationType> locationType)
    {
        return [.. locationType.Select(ToLocationDetailsType)];
    }
}
