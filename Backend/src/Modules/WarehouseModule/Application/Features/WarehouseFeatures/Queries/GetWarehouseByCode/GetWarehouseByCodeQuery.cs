using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByCode;

public record GetWarehouseByCodeQuery(string Code) : IRequest<Result<WarehouseDetailsResponse>>;
