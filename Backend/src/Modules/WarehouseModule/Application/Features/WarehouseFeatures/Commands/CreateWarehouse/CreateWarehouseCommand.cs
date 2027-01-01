using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Requests;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.CreateWarehouse;

public record CreateWarehouseCommand(string CreatedBy, CreateWarehouseRequest DTO) : IRequest<Result<WarehouseResponse>>;
