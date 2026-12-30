using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DisableStorageStock;

public record DisableStorageStockCommand(Guid Id, string UpdatedBy) : IRequest<Result<LocationTypeResponse>>;