namespace WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;

public record LocationTypeDetailsResponse(
    Guid Id,
    string Name,
    string Status,
    bool CanStoreStock,
    DateTime CreatedAt,
    string CreatedBy,
    DateTime? UpdatedAt,
    string? UpdatedBy,
    ICollection<Guid> AllowedChild
);