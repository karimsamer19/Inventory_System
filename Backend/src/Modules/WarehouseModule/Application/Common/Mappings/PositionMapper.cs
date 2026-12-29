using WarehouseModule.Application.DTOs.PositionDTOs.Requests;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Common.Mappings;

public static class PositionMapper
{
    public static PositionResponse ToPositionResponse(Position position)
    {
        return new(position.Id, position.Name, position.Status.ToString());
    }
    public static ICollection<PositionResponse> ToPositionResponses(ICollection<Position> positions)
    {
        return [.. positions.Select(ToPositionResponse)];
    }
    public static PositionDetailsResponse ToPositionDetailsResponse(Position position)
    {
        return new(
            position.Id,
            position.Name,
            position.Status.ToString(),
            position.CreatedAt,
            position.CreatedById,
            position.UpdatedAt,
            position.UpdatedById
        );
    }
    public static Position ToPosition(CreatePositionRequest position, string createdById)
    {
        return new(
            position.Name,
            createdById
        );
    }
    public static ICollection<PositionDetailsResponse> ToPositionDetailsResponses(ICollection<Position> positions)
    {
        return [.. positions.Select(ToPositionDetailsResponse)];
    }
}
