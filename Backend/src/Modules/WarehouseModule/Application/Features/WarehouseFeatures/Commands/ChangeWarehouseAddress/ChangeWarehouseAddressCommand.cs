using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.WarehouseDTOs;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.ChangeWarehouseAddress;

public record ChangeWarehouseAddressCommand(
    Guid Id,
    AddressDto Address,
    string UpdatedBy
) : IRequest<Result<WarehouseResponse>>;
