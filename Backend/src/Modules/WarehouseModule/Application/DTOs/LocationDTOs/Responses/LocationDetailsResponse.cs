namespace WarehouseModule.Application.DTOs.LocationDTOs.Responses;

public record LocationDetailsResponse(
    Guid Id,
    string Name,
    string Code,
    Guid WarehouseId,
    Guid LocationTypeId,
    Guid? ParentLocationId,
    string LocationPurpose,
    string Status,
    DateTime CreatedAt,
    string CreatedBy,
    DateTime? UpdatedAt,
    string? UpdatedBy,
    ICollection<Guid> ChildrenIds
);
