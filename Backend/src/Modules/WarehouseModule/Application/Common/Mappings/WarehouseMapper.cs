using WarehouseModule.Application.DTOs.WarehouseDTOs;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Requests;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.ValueObjects;

namespace WarehouseModule.Application.Common.Mappings;

public static class WarehouseMapper
{
    public static Address ToAddress(AddressDto dto)
    {
        return new(
            dto.Street,
            dto.City,
            dto.State,
            dto.Country,
            dto.PostalCode
        );
    }

    public static AddressDto ToAddressDto(Address address)
    {
        return new(
            address.Street,
            address.City,
            address.State,
            address.Country,
            address.PostalCode
        );
    }

    public static Warehouse ToWarehouse(CreateWarehouseRequest request, string createdById)
    {
        return new(
            request.Name,
            request.Code,
            ToAddress(request.Address),
            createdById
        );
    }

    public static WarehouseResponse ToWarehouseResponse(Warehouse warehouse)
    {
        return new(
            warehouse.Id,
            warehouse.Name,
            warehouse.Code,
            warehouse.Status.ToString(),
            ToAddressDto(warehouse.Address)
        );
    }

    public static ICollection<WarehouseResponse> ToWarehouseResponses(ICollection<Warehouse> warehouses)
    {
        return [.. warehouses.Select(ToWarehouseResponse)];
    }

    public static WarehouseDetailsResponse ToWarehouseDetailsResponse(Warehouse warehouse)
    {
        return new(
            warehouse.Id,
            warehouse.Name,
            warehouse.Code,
            warehouse.Status.ToString(),
            ToAddressDto(warehouse.Address),
            warehouse.CreatedAt,
            warehouse.CreatedById,
            warehouse.UpdatedAt,
            warehouse.UpdatedById
        );
    }

    public static ICollection<WarehouseDetailsResponse> ToWarehouseDetailsResponses(ICollection<Warehouse> warehouses)
    {
        return [.. warehouses.Select(ToWarehouseDetailsResponse)];
    }
}
