using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Requests;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.UpdateWarehouse;

public record UpdateWarehouseCommand(Guid Id, UpdateWarehouseRequest DTO, string UpdatedBy) : IRequest<Result<WarehouseResponse>>;
