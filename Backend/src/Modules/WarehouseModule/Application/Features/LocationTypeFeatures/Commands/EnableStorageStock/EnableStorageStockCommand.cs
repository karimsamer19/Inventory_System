using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.EnableStorageStock;

public record EnableStorageStockCommand(Guid Id, string UpdatedBy) : IRequest<Result<LocationTypeResponse>>;
