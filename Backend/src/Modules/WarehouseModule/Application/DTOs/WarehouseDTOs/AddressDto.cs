namespace WarehouseModule.Application.DTOs.WarehouseDTOs;

public record AddressDto(
    string Street,
    string City,
    string State,
    string Country,
    string PostalCode
);
