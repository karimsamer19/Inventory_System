using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Common.Mappings;

public static class LocationMapper
{
    public static LocationResponse ToLocationResponse(Location location)
    {
        return new(
            location.Id,
            location.Name,
            location.Code,
            location.WarehouseId,
            location.LocationTypeId,
            location.ParentLocationId,
            location.LocationPurpose.ToString(),
            location.Status.ToString()
        );
    }

    public static ICollection<LocationResponse> ToLocationResponses(ICollection<Location> locations)
    {
        return [.. locations.Select(ToLocationResponse)];
    }

    public static LocationDetailsResponse ToLocationDetailsResponse(Location location)
    {
        return new(
            location.Id,
            location.Name,
            location.Code,
            location.WarehouseId,
            location.LocationTypeId,
            location.ParentLocationId,
            location.LocationPurpose.ToString(),
            location.Status.ToString(),
            location.CreatedAt,
            location.CreatedById,
            location.UpdatedAt,
            location.UpdatedById,
            [.. location.Children.Select(c => c.Id)]
        );
    }

    public static ICollection<LocationDetailsResponse> ToLocationDetailsResponses(ICollection<Location> locations)
    {
        return [.. locations.Select(ToLocationDetailsResponse)];
    }
}
